using System.Globalization;
using System.Text;

namespace SikkhaMontri.Modules.Questions.Domain;

/// <summary>
/// Search text for QB-08. The question's published wording (stimulus, body, statements, options, CQ parts) and the
/// student's query go through the same <see cref="Normalize"/>, so a plain substring match works for Bangla:
/// Unicode NFC (so ড় typed either way matches), Bangla digits to ASCII (১০ = 10), lower case, LaTeX and Markdown
/// symbols and zero-width joiners removed, whitespace collapsed. The column uses a binary collation, so the match is exact.
/// </summary>
public static class QuestionSearchText
{
    public const int MinQueryLength = 2;
    public const int MaxQueryLength = 100;

    /// <summary>The searchable text of one version. Admin publishing (T2.4) must store this on the question.</summary>
    public static string Of(QuestionContent content, string? stimulusBody = null)
    {
        var parts = new List<string?> { stimulusBody, content.Body };
        parts.AddRange(content.Statements.Select(s => s.Body));
        parts.AddRange(content.Options.Select(o => o.Body));
        parts.AddRange(content.CqParts.Select(p => p.Body));
        return Normalize(string.Join(" ", parts.Where(p => !string.IsNullOrWhiteSpace(p))));
    }

    public static string Normalize(string? text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";
        var sb = new StringBuilder(text.Length);
        var space = false;
        foreach (var raw in text.Normalize(NormalizationForm.FormC))
        {
            var ch = raw switch
            {
                >= '০' and <= '৯' => (char)('0' + (raw - '০')),
                '‌' or '‍' or '﻿' => '\0',
                '$' or '\\' or '{' or '}' or '*' or '_' or '#' or '^' or '`' or '~' or '|' => ' ',
                _ => char.ToLowerInvariant(raw),
            };
            if (ch == '\0') continue;
            if (char.IsWhiteSpace(ch) || char.GetUnicodeCategory(ch) == UnicodeCategory.Control)
            {
                space = sb.Length > 0;
                continue;
            }
            if (space) { sb.Append(' '); space = false; }
            sb.Append(ch);
        }
        return sb.ToString();
    }

    /// <summary>The words of a normalised query; every word must appear in the question.</summary>
    public static IReadOnlyList<string> Terms(string normalizedQuery) =>
        normalizedQuery.Split(' ', StringSplitOptions.RemoveEmptyEntries).Distinct().Take(8).ToList();
}
