using Microsoft.EntityFrameworkCore;
using SikkhaMontri.BuildingBlocks.Time;
using SikkhaMontri.Modules.Questions.Domain;
using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application.Dev;

/// <summary>Development only: a few bookmarks for the demo student, one or two per subject, saved over the last days.</summary>
public sealed class DemoBookmarks(QuestionsDbContext db, IClock clock)
{
    public async Task EnsureAsync(string userPublicId, CancellationToken ct = default)
    {
        if (await db.Bookmarks.AnyAsync(b => b.UserPublicId == userPublicId, ct)) return;
        var picks = (await GetQuestions.Published(db).Where(q => q.Type == QuestionTypes.Mcq).OrderBy(q => q.Id).ToListAsync(ct))
            .GroupBy(q => q.SubjectId).SelectMany(g => g.Where((_, i) => i % 7 == 3).Take(2)).ToList();
        var now = clock.UtcNow;
        for (var i = 0; i < picks.Count; i++)
        {
            var at = now.AddHours(-(i * 17 + 3));
            db.Bookmarks.Add(new QuestionBookmark { UserPublicId = userPublicId, QuestionId = picks[i].Id, CreatedAt = at, UpdatedAt = at });
        }
        await db.SaveChangesAsync(ct);
    }
}
