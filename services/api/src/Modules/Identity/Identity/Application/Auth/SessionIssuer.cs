using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SikkhaMontri.BuildingBlocks.Text;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Catalogue.Contracts;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>Opens a device session and returns the token pair. Shared by OTP and Google sign-in.</summary>
public sealed class SessionIssuer(IdentityDbContext db, TokenIssuer tokens, IOptions<JwtOptions> jwt, ICatalogueApi catalogue, IClock clock)
{
    public async Task<AuthResponse> OpenAsync(User user, bool isNew, DeviceInfo? device, string? ip, CancellationToken ct)
    {
        var now = clock.UtcNow;
        var refresh = TokenIssuer.NewRefreshToken();
        var session = new UserSession
        {
            PublicId = PublicId.New("s", 10),
            UserId = user.Id,
            RefreshTokenHash = TokenIssuer.Hash(refresh),
            DeviceName = device?.Name,
            Platform = device?.Platform ?? Platforms.Web,
            Ip = ip,
            ExpiresAt = now.AddDays(jwt.Value.RefreshTokenDays),
        };
        db.Sessions.Add(session);
        user.LastActiveAt = now;
        await db.SaveChangesAsync(ct);

        var batchId = await db.AcademicProfiles.Where(p => p.UserId == user.Id).Select(p => p.BatchId).FirstOrDefaultAsync(ct);
        var batch = batchId is null ? null : (await catalogue.DescribeAsync(null, null, batchId, ct)).Batch;

        return new AuthResponse(
            tokens.CreateAccessToken(user.PublicId, session.PublicId, user.Role, now),
            refresh,
            tokens.AccessTokenSeconds,
            isNew,
            new AuthUserDto(user.PublicId, user.FullName, batch));
    }
}
