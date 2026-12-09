using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.RateLimiting;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Admin.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure.Sms;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>POST /auth/otp/send — sends a 6-digit code (ACC-01). Limits: 3 per 10 minutes per phone, 10 per hour per IP.</summary>
public sealed class SendOtp(IdentityDbContext db, OtpHasher hasher, ISmsSender sms, IRateLimitStore limits, ISettings settings, IClock clock)
{
    public async Task<SendOtpResponse> HandleAsync(SendOtpRequest request, string? ip, CancellationToken ct)
    {
        var phone = BdPhone.Normalize(request.Phone) ?? throw Errors.Validation("phone", "Enter a valid Bangladesh mobile number.");

        var perPhone = limits.Hit($"otp:send:phone:{phone}", await settings.GetAsync(SettingKeys.OtpSendPerPhonePer10Min, ct), TimeSpan.FromMinutes(10));
        if (!perPhone.Allowed) throw Errors.RateLimited(perPhone.RetryAfter);
        if (ip is not null)
        {
            var perIp = limits.Hit($"otp:send:ip:{ip}", await settings.GetAsync(SettingKeys.OtpSendPerIpPerHour, ct), TimeSpan.FromHours(1));
            if (!perIp.Allowed) throw Errors.RateLimited(perIp.RetryAfter);
        }

        var now = clock.UtcNow;
        var ttlMinutes = await settings.GetAsync(SettingKeys.OtpTtlMinutes, ct);

        // A new code replaces any earlier unused one for this phone.
        await db.OtpCodes
            .Where(o => o.Phone == phone && o.Purpose == OtpPurposes.Login && o.UsedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(o => o.UsedAt, now), ct);

        var code = OtpHasher.NewCode();
        db.OtpCodes.Add(new OtpCode
        {
            Phone = phone,
            CodeHash = hasher.Hash(phone, code),
            Purpose = OtpPurposes.Login,
            ExpiresAt = now.AddMinutes(ttlMinutes),
        });
        await db.SaveChangesAsync(ct);
        await sms.SendOtpAsync(phone, code, ct);

        return new SendOtpResponse(ttlMinutes * 60, await settings.GetAsync(SettingKeys.OtpResendAfterSeconds, ct), 6);
    }
}
