using FluentValidation;

namespace SikkhaMontri.Files.Application;

public sealed record CreateUploadRequest(string Purpose, string FileName, string ContentType, long SizeBytes);

/// <param name="UploadUrl">PUT the bytes here with the same Content-Type, before <paramref name="ExpiresAt"/>.</param>
public sealed record CreateUploadResponse(string FileId, string UploadUrl, string UploadMethod, DateTime ExpiresAt);

public sealed record FileDto(
    string Id,
    string Purpose,
    string Status,
    string Visibility,
    string ContentType,
    long SizeBytes,
    int? Width,
    int? Height,
    /// <summary>Permanent link for ready public files; null otherwise (ask /url for a signed link).</summary>
    string? Url,
    IReadOnlyDictionary<string, string> Variants,
    DateTime CreatedAt);

public sealed record FileUrlResponse(string Url, DateTime? ExpiresAt);

public sealed record AttachRequest(string OwnerUserId, string Purpose, string RefType, string RefId);
public sealed record AttachedFileDto(string FileId, string Purpose, string Visibility, string? Url, IReadOnlyDictionary<string, string> Variants);
public sealed record UrlsRequest(IReadOnlyList<string> FileIds);

public sealed class CreateUploadRequestValidator : AbstractValidator<CreateUploadRequest>
{
    public CreateUploadRequestValidator()
    {
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(30);
        RuleFor(x => x.FileName).NotEmpty().MaximumLength(255);
        RuleFor(x => x.ContentType).NotEmpty().MaximumLength(100);
        RuleFor(x => x.SizeBytes).GreaterThan(0);
    }
}

public sealed class AttachRequestValidator : AbstractValidator<AttachRequest>
{
    public AttachRequestValidator()
    {
        RuleFor(x => x.OwnerUserId).NotEmpty().MaximumLength(20);
        RuleFor(x => x.Purpose).NotEmpty().MaximumLength(30);
        RuleFor(x => x.RefType).NotEmpty().MaximumLength(40);
        RuleFor(x => x.RefId).NotEmpty().MaximumLength(40);
    }
}

public sealed class UrlsRequestValidator : AbstractValidator<UrlsRequest>
{
    public UrlsRequestValidator() => RuleFor(x => x.FileIds).NotNull().Must(l => l.Count <= 200).WithMessage("At most 200 ids.");
}
