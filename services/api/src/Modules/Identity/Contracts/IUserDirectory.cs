namespace SikkhaMontri.Modules.Identity.Contracts;

/// <summary>Read-only student facts other modules may show (leaderboards, setup checklist). Never phone or e-mail.</summary>
public interface IUserDirectory
{
    /// <summary>Display names and avatar URLs by public id; unknown ids are left out.</summary>
    Task<IReadOnlyDictionary<string, UserCard>> GetCardsAsync(IReadOnlyCollection<string> userPublicIds, CancellationToken ct = default);

    /// <summary>Setup checklist facts for one student; null when the account does not exist.</summary>
    Task<ProfileFacts?> GetProfileFactsAsync(string userPublicId, CancellationToken ct = default);
}

public sealed record UserCard(string UserPublicId, string? Name, string? AvatarUrl);

/// <param name="ProfileComplete">Gender and institution are filled in (setup task "complete your profile").</param>
public sealed record ProfileFacts(string? Name, bool ProfileComplete, bool HasAvatar, long? BatchId);
