using SikkhaMontri.Modules.Questions.Infrastructure;

namespace SikkhaMontri.Modules.Questions.Application.Dev;

/// <summary>Development demo data only: the public id of a past paper from the sample seed, by its seed number.</summary>
public static class SeedPapers
{
    public static string PublicId(long seedId) => QuestionsSeed.SourcePapers.Single(p => p.Id == seedId).PublicId;
}
