using System.IO.Compression;
using System.Text;
using SikkhaMontri.Files.Infrastructure.Processing;

namespace SikkhaMontri.Files.Tests;

public class ContentSnifferTests
{
    private static Task<string?> Detect(byte[] bytes) => ContentSniffer.DetectAsync(new MemoryStream(bytes), CancellationToken.None);

    [Fact]
    public async Task Detects_images_and_video_by_signature()
    {
        (await Detect([0xFF, 0xD8, 0xFF, 0xE0, 0, 0])).Should().Be("image/jpeg");
        (await Detect([0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A, 0])).Should().Be("image/png");
        (await Detect([.. "RIFF"u8, 0, 0, 0, 0, .. "WEBP"u8])).Should().Be("image/webp");
        (await Detect([0, 0, 0, 0x18, .. "ftypmp42"u8])).Should().Be("video/mp4");
        (await Detect([0, 0, 0, 0x14, .. "ftypqt  "u8])).Should().Be("video/quicktime");
    }

    [Fact]
    public async Task Tells_xlsx_from_docx()
    {
        (await Detect(Zip("xl/workbook.xml"))).Should().Be(ContentSniffer.Xlsx);
        (await Detect(Zip("word/document.xml"))).Should().Be(ContentSniffer.Docx);
        (await Detect(Zip("other.txt"))).Should().BeNull();
    }

    [Fact]
    public async Task Text_is_csv_but_binary_is_unknown()
    {
        (await Detect(Encoding.UTF8.GetBytes("নাম,রোল\nরহিম,১\n"))).Should().Be("text/csv");
        (await Detect([0x00, 0x01, 0x02, 0xFE])).Should().BeNull();
    }

    private static byte[] Zip(string entry)
    {
        using var ms = new MemoryStream();
        using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true)) zip.CreateEntry(entry);
        return ms.ToArray();
    }
}
