namespace SikkhaMontri.Modules.Identity.Contracts;

/// <summary>
/// Raised once when a new student account is created (phone or Google). Listeners arrive in later
/// milestones, e.g. the AI module grants the sign-up credits (T7.1).
/// </summary>
public sealed record UserSignedUp(string UserPublicId, DateTime OccurredAt);

public interface IUserSignedUpHandler
{
    Task HandleAsync(UserSignedUp e, CancellationToken ct);
}
