using System.IO.Compression;
using System.Text;

namespace SikkhaMontri.Files.Infrastructure.Processing;

/// <summary>Finds a file's real type from its first bytes, never from its name or the declared type.</summary>
public static class ContentSniffer
{
    public const string Jpeg = "image/jpeg";
    public const string Png = "image/png";
    public const string Webp = "image/webp";
    public const string Mp4 = "video/mp4";
    public const string Mov = "video/quicktime";
    public const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
    public const string Docx = "application/vnd.openxmlformats-officedocument.wordprocessingml.document";
    public const string Csv = "text/csv";

    public static async Task<string?> DetectAsync(Stream stream, CancellationToken ct)
    {
        var head = new byte[4096];
        var read = await stream.ReadAtLeastAsync(head, head.Length, throwOnEndOfStream: false, ct);
        var b = head.AsSpan(0, read);

        if (b.Length >= 3 && b[0] == 0xFF && b[1] == 0xD8 && b[2] == 0xFF) return Jpeg;
        if (b.Length >= 8 && b[..8].SequenceEqual(new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A })) return Png;
        if (b.Length >= 12 && Ascii(b[..4]) == "RIFF" && Ascii(b[8..12]) == "WEBP") return Webp;
        if (b.Length >= 12 && Ascii(b[4..8]) == "ftyp") return Ascii(b[8..12]) == "qt  " ? Mov : Mp4;

        if (b.Length >= 4 && b[0] == 0x50 && b[1] == 0x4B && b[2] == 0x03 && b[3] == 0x04)
        {
            if (!stream.CanSeek) return null;
            stream.Position = 0;
            try
            {
                using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: true);
                if (zip.Entries.Any(e => e.FullName.StartsWith("xl/", StringComparison.Ordinal))) return Xlsx;
                if (zip.Entries.Any(e => e.FullName.StartsWith("word/", StringComparison.Ordinal))) return Docx;
            }
            catch (InvalidDataException) { }
            return null;
        }

        // CSV has no signature: accept readable UTF-8 text without NUL bytes.
        if (read > 0 && !b.Contains((byte)0) && IsUtf8(b, truncated: read == head.Length)) return Csv;
        return null;
    }

    private static string Ascii(ReadOnlySpan<byte> s) => Encoding.ASCII.GetString(s);

    /// <param name="truncated">The 4 KB window cut the file, so the last character may be split: allow up to 3 dropped bytes.</param>
    private static bool IsUtf8(ReadOnlySpan<byte> s, bool truncated)
    {
        var strict = new UTF8Encoding(false, true);
        for (var drop = 0; drop <= (truncated ? 3 : 0) && drop < s.Length; drop++)
        {
            try
            {
                strict.GetString(s[..(s.Length - drop)]);
                return true;
            }
            catch (DecoderFallbackException) { }
        }
        return false;
    }

    public static string ExtensionFor(string contentType) => contentType switch
    {
        Jpeg => "jpg",
        Png => "png",
        Webp => "webp",
        Mp4 => "mp4",
        Mov => "mov",
        Xlsx => "xlsx",
        Docx => "docx",
        Csv => "csv",
        _ => "bin",
    };

    public static bool IsImage(string contentType) => contentType is Jpeg or Png or Webp;
}
