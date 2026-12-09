using System.Text.Json;

namespace SikkhaMontri.Modules.Questions.Domain;

/// <summary>
/// The wording of one question version, stored as JSON in question_versions.body_json. Markdown with LaTeX
/// ($…$ inline, $$…$$ block); images are public File Service URLs inside the Markdown.
/// </summary>
public sealed record QuestionContent
{
    public string Body { get; init; } = "";
    public IReadOnlyList<OptionContent> Options { get; init; } = [];
    public IReadOnlyList<StatementContent> Statements { get; init; } = [];
    public IReadOnlyList<CqPartContent> CqParts { get; init; } = [];
    /// <summary>Model answer for written, knowledge and comprehension questions.</summary>
    public string? Answer { get; init; }

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);
    public string ToJson() => JsonSerializer.Serialize(this, Json);
    public static QuestionContent FromJson(string json) => JsonSerializer.Deserialize<QuestionContent>(json, Json) ?? new QuestionContent();
}

/// <summary>Option ka/kha/ga/gha.</summary>
public sealed record OptionContent(string Label, string Body, bool IsCorrect);

/// <summary>Statement i/ii/iii of a multi-statement MCQ.</summary>
public sealed record StatementContent(string Numeral, string Body);

/// <summary>CQ part ka/kha/ga/gha with its kind (knowledge, comprehension, application, higher) and marks.</summary>
public sealed record CqPartContent(string Part, string Kind, decimal Marks, string Body, string? Answer);

/// <summary>Shape rules per question type. Admin editing (T2.4) and imports (T2.5) run the same check.</summary>
public static class QuestionContentRules
{
    public static readonly string[] OptionLabels = ["ka", "kha", "ga", "gha"];
    public static readonly string[] Numerals = ["i", "ii", "iii"];
    public static readonly string[] CqKinds = ["knowledge", "comprehension", "application", "higher"];

    /// <summary>Problems with the content for this type; empty when valid.</summary>
    public static List<string> Check(string type, QuestionContent c)
    {
        var errors = new List<string>();
        if (string.IsNullOrWhiteSpace(c.Body)) errors.Add("body is required.");

        if (QuestionTypes.HasOptions(type))
        {
            if (!c.Options.Select(o => o.Label).SequenceEqual(OptionLabels)) errors.Add("options must be ka, kha, ga, gha in order.");
            if (c.Options.Count(o => o.IsCorrect) != 1) errors.Add("exactly one option must be correct.");
            if (c.Options.Any(o => string.IsNullOrWhiteSpace(o.Body))) errors.Add("every option needs text.");
        }
        else if (c.Options.Count > 0) errors.Add($"{type} questions have no options.");

        if (type == QuestionTypes.McqStatement)
        {
            if (!c.Statements.Select(s => s.Numeral).SequenceEqual(Numerals)) errors.Add("statements must be i, ii, iii in order.");
        }
        else if (c.Statements.Count > 0) errors.Add("only mcq_statement questions have statements.");

        if (type == QuestionTypes.Cq)
        {
            if (!c.CqParts.Select(p => p.Part).SequenceEqual(OptionLabels)) errors.Add("CQ parts must be ka, kha, ga, gha in order.");
            if (c.CqParts.Any(p => !CqKinds.Contains(p.Kind))) errors.Add("unknown CQ part kind.");
            if (c.CqParts.Any(p => p.Marks <= 0)) errors.Add("CQ part marks must be positive.");
        }
        else if (c.CqParts.Count > 0) errors.Add("only cq questions have parts.");

        if (type is QuestionTypes.Written or QuestionTypes.Knowledge or QuestionTypes.Comprehension && string.IsNullOrWhiteSpace(c.Answer))
            errors.Add($"{type} questions need an answer.");
        return errors;
    }
}
