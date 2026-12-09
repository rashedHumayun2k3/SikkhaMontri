using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Errors;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Identity.Domain;
using SikkhaMontri.Modules.Identity.Infrastructure;
using SikkhaMontri.Modules.Identity.Infrastructure.Google;

namespace SikkhaMontri.Modules.Identity.Application.Auth;

/// <summary>
/// POST /auth/google — signs in with a Google ID token (ACC-02). A verified email that already belongs to a
/// student links Google to that account; otherwise a new account is created.
/// </summary>
public sealed class SignInWithGoogle(IdentityDbContext db, IGoogleTokenVerifier verifier, UserProvisioning provisioning,
    SessionIssuer sessions, IClock clock)
{
    public async Task<AuthResponse> HandleAsync(GoogleSignInRequest request, string? ip, string language, CancellationToken ct)
    {
        var google = await verifier.VerifyAsync(request.IdToken, ct) ?? throw Errors.Unauthenticated("The Google sign-in could not be verified.");
        var email = google.EmailVerified ? google.Email?.Trim().ToLowerInvariant() : null;

        var isNew = false;
        var link = await db.AuthProviders.FirstOrDefaultAsync(p => p.Provider == AuthProviders.Google && p.ProviderUserId == google.Subject, ct);
        User? user = link is null ? null : await db.Users.FirstAsync(u => u.Id == link.UserId, ct);

        if (user is null && email is not null)
        {
            user = await db.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
            if (user is not null)
            {
                db.AuthProviders.Add(new UserAuthProvider
                {
                    UserId = user.Id, Provider = AuthProviders.Google, ProviderUserId = google.Subject, LinkedAt = clock.UtcNow,
                });
                await db.SaveChangesAsync(ct);
            }
        }

        if (user is null)
        {
            if (email is null) throw Errors.Validation("idToken", "The Google account has no verified email.");
            try
            {
                user = await provisioning.CreateAsync(AuthProviders.Google, google.Subject, null, email, google.Name, language, ct);
                isNew = true;
            }
            catch (DbUpdateException ex) when (UserProvisioning.IsUniqueViolation(ex))
            {
                db.ChangeTracker.Clear();
                user = await db.Users.FirstAsync(u => u.Email == email, ct);
            }
        }

        if (user.Status != UserStatuses.Active) throw Errors.Forbidden(ErrorCodes.AccountBlocked);
        return await sessions.OpenAsync(user, isNew, request.Device, ip, ct);
    }
}
