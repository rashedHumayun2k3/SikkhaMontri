using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure.Tokens;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>POST /auth/refresh — swaps a refresh token for a new pair. The old refresh token stops working at once (rotation).</summary>
public sealed class RefreshSession(IdentityDbContext db, TokenIssuer tokens, IOptions<JwtOptions> jwt, IClock clock)
{
    public async Task<TokenPairResponse> HandleAsync(RefreshRequest request, CancellationToken ct)
    {
        var now = clock.UtcNow;
        var oldHash = TokenIssuer.Hash(request.RefreshToken);

        var session = await db.Sessions.AsNoTracking().Include(s => s.User)
            .FirstOrDefaultAsync(s => s.RefreshTokenHash == oldHash, ct);
        if (session is null || session.RevokedAt is not null || session.ExpiresAt <= now || session.User!.Status != UserStatuses.Active)
            throw Errors.Unauthenticated();

        var refresh = TokenIssuer.NewRefreshToken();
        var newHash = TokenIssuer.Hash(refresh);
        var expires = now.AddDays(jwt.Value.RefreshTokenDays);

        // Conditional update: if two refreshes race with the same token, only one wins.
        var rotated = await db.Sessions
            .Where(s => s.Id == session.Id && s.RefreshTokenHash == oldHash && s.RevokedAt == null)
            .ExecuteUpdateAsync(s => s
                .SetProperty(x => x.RefreshTokenHash, newHash)
                .SetProperty(x => x.ExpiresAt, expires)
                .SetProperty(x => x.UpdatedAt, now), ct);
        if (rotated == 0) throw Errors.Unauthenticated();

        await db.Users.Where(u => u.Id == session.UserId).ExecuteUpdateAsync(s => s.SetProperty(u => u.LastActiveAt, now), ct);

        return new TokenPairResponse(
            tokens.CreateAccessToken(session.User.PublicId, session.PublicId, session.User.Role, now),
            refresh,
            tokens.AccessTokenSeconds);
    }
}
