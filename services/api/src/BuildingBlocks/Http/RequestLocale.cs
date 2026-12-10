using Microsoft.AspNetCore.Http;

namespace SikkhaMontri.BuildingBlocks.Http;

/// <summary>The language of the current request ("bn" by default, "en" when Accept-Language asks for it), for text the server builds.</summary>
public interface IRequestLocale
{
    string Language { get; }

    /// <summary>The English text when the request is in English and one exists, otherwise the Bangla text.</summary>
    string Pick(string bn, string? en);
}

public sealed class RequestLocale(IHttpContextAccessor accessor) : IRequestLocale
{
    public string Language => accessor.HttpContext is { } context ? RequestLanguage.Of(context) : "bn";

    public string Pick(string bn, string? en) => Language == "en" && !string.IsNullOrWhiteSpace(en) ? en : bn;
}
