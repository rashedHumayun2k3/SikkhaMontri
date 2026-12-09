namespace SikkhaMontri.Files.Domain;

public static class FileStatuses
{
    public const string Pending = "pending";
    public const string Processing = "processing";
    public const string Ready = "ready";
    public const string Rejected = "rejected";
    public const string Deleted = "deleted";
}

public static class Visibilities
{
    public const string Public = "public";
    public const string Private = "private";
}

public static class Buckets
{
    public const string Quarantine = "quarantine";
    public const string Public = "public";
    public const string Private = "private";
}

public static class FileEventTypes
{
    public const string Requested = "requested";
    public const string Uploaded = "uploaded";
    public const string Scanned = "scanned";
    public const string Rejected = "rejected";
    public const string Attached = "attached";
    public const string Detached = "detached";
    public const string Downloaded = "downloaded";
    public const string Deleted = "deleted";
}

/// <summary>files — one uploaded file. <c>owner_user_id</c> is the student's public id from the access token.</summary>
public sealed class FileRecord
{
    public long Id { get; set; }
    public string PublicId { get; set; } = "";
    public string OwnerUserId { get; set; } = "";
    public string Purpose { get; set; } = "";
    public string Status { get; set; } = FileStatuses.Pending;
    public string Visibility { get; set; } = Visibilities.Private;
    public string Bucket { get; set; } = Buckets.Quarantine;
    public string ObjectKey { get; set; } = "";
    public string OriginalName { get; set; } = "";
    public string ContentType { get; set; } = "";
    public long SizeBytes { get; set; }
    public string? Sha256 { get; set; }
    public int? Width { get; set; }
    public int? Height { get; set; }
    public int? DurationSec { get; set; }
    public string? ScanResult { get; set; }
    public string? RefType { get; set; }
    public string? RefId { get; set; }
    public DateTime? AttachedAt { get; set; }
    /// <summary>While pending: when the upload link stops working.</summary>
    public DateTime? ExpiresAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? DeletedAt { get; set; }

    public List<FileVariant> Variants { get; set; } = [];
}

/// <summary>file_variants — resized copies of an image (thumb_200, md_800), in the same bucket as the file.</summary>
public sealed class FileVariant
{
    public long Id { get; set; }
    public long FileId { get; set; }
    public string Variant { get; set; } = "";
    public string ObjectKey { get; set; } = "";
    public int Width { get; set; }
    public int Height { get; set; }
    public long SizeBytes { get; set; }
}

/// <summary>upload_purposes — the rules for each kind of upload (types, size, who, visibility, retention, quota).</summary>
public sealed class UploadPurpose
{
    public long Id { get; set; }
    public string Purpose { get; set; } = "";
    /// <summary>Comma-separated MIME types.</summary>
    public string AllowedTypes { get; set; } = "";
    public long MaxBytes { get; set; }
    public string Visibility { get; set; } = Visibilities.Private;
    /// <summary>Comma-separated token roles (student, content_editor, teacher, admin).</summary>
    public string AllowedRoles { get; set; } = "";
    /// <summary>Null = keep until replaced or forever.</summary>
    public int? RetentionDays { get; set; }
    public int DailyQuotaMb { get; set; }

    public string[] Types => AllowedTypes.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    public string[] Roles => AllowedRoles.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
}

/// <summary>file_events — append-only history of a file.</summary>
public sealed class FileEvent
{
    public long Id { get; set; }
    public long FileId { get; set; }
    public string Event { get; set; } = "";
    public string? Actor { get; set; }
    public DateTime CreatedAt { get; set; }
}
