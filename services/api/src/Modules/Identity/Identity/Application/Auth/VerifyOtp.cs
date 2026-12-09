using System.Net;
using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>
/// POST /auth/otp/verify — checks the code and signs in, creating the account on first use (isNew: true).
/// 5 wrong codes make the code void.
/// </summary>
public sealed class VerifyOtp(IdentityDbContext db, OtpHasher hasher, UserProvisioning provisioning, SessionIssuer sessions,
    ISettings settings, IClock clock)
{
    public async Task<AuthResponse> HandleAsync(VerifyOtpRequest request, string? ip, string language, CancellationToken ct)
    {
        var phone = BdPhone.Normalize(request.Phone) ?? throw Errors.Validation("phone", "Enter a valid Bangladesh mobile number.");
        var now = clock.UtcNow;
        var maxWrong = await settings.GetAsync(SettingKeys.OtpMaxWrongAttempts, ct);

        var otp = await db.OtpCodes
            .Where(o => o.Phone == phone && o.Purpose == OtpPurposes.Login && o.UsedAt == null)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync(ct);

        if (otp is null || otp.ExpiresAt <= now || otp.AttemptCount >= maxWrong)
            throw new AppException(HttpStatusCode.BadRequest, ErrorCodes.OtpExpired, "Request a new code.");

        if (!hasher.Matches(phone, request.Code, otp.CodeHash))
        {
            // Atomic increment, so parallel guesses cannot get more than maxWrong tries.
            await db.OtpCodes.Where(o => o.Id == otp.Id).ExecuteUpdateAsync(s => s.SetProperty(o => o.AttemptCount, o => o.AttemptCount + 1), ct);
            var used = await db.OtpCodes.Where(o => o.Id == otp.Id).Select(o => o.AttemptCount).FirstAsync(ct);
            var left = Math.Max(0, maxWrong - used);
            if (left == 0)
                await db.OtpCodes.Where(o => o.Id == otp.Id).ExecuteUpdateAsync(s => s.SetProperty(o => o.UsedAt, now), ct);
            throw new AppException(HttpStatusCode.BadRequest, ErrorCodes.OtpInvalid).With("attemptsLeft", left);
        }

        // Use the code exactly once, even if two requests arrive together.
        var claimed = await db.OtpCodes.Where(o => o.Id == otp.Id && o.UsedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.UsedAt, now), ct);
        if (claimed == 0) throw new AppException(HttpStatusCode.BadRequest, ErrorCodes.OtpExpired, "Request a new code.");

        var isNew = false;
        var user = await db.Users.FirstOrDefaultAsync(u => u.Phone == phone, ct);
        if (user is null)
        {
            try
            {
                user = await provisioning.CreateAsync(AuthProviders.Phone, phone, phone, null, null, language, ct);
                isNew = true;
            }
            catch (DbUpdateException ex) when (UserProvisioning.IsUniqueViolation(ex))
            {
                db.ChangeTracker.Clear();
                user = await db.Users.FirstAsync(u => u.Phone == phone, ct);
            }
        }

        if (user.Status != UserStatuses.Active) throw Errors.Forbidden(ErrorCodes.AccountBlocked);
        return await sessions.OpenAsync(user, isNew, request.Device, ip, ct);
    }
}
