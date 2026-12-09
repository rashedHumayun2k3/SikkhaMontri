using System.Text;
using SkiaSharp;

namespace SikkhaMontri.Api.Tests.EndToEnd;

public static class TestImages
{
    public static byte[] Png(int width, int height) => Encode(width, height, SKEncodedImageFormat.Png);

    /// <summary>A JPEG with an EXIF block (APP1) holding a marker string, to prove re-encoding drops it.</summary>
    public static byte[] JpegWithExif(int width, int height, string marker)
    {
        var jpeg = Encode(width, height, SKEncodedImageFormat.Jpeg);
        var payload = new List<byte>();
        payload.AddRange(Encoding.ASCII.GetBytes("Exif\0\0"));
        payload.AddRange([0x4D, 0x4D, 0x00, 0x2A, 0x00, 0x00, 0x00, 0x08, 0x00, 0x00, 0x00, 0x00, 0x00, 0x00]); // TIFF header, empty IFD
        payload.AddRange(Encoding.ASCII.GetBytes(marker));
        var length = payload.Count + 2;
        var app1 = new List<byte> { 0xFF, 0xE1, (byte)(length >> 8), (byte)(length & 0xFF) };
        app1.AddRange(payload);
        return [.. jpeg[..2], .. app1, .. jpeg[2..]];
    }

    private static byte[] Encode(int width, int height, SKEncodedImageFormat format)
    {
        using var bitmap = new SKBitmap(width, height);
        using (var canvas = new SKCanvas(bitmap))
        {
            canvas.Clear(SKColors.SteelBlue);
            using var paint = new SKPaint { Color = SKColors.Orange };
            canvas.DrawCircle(width / 2f, height / 2f, Math.Min(width, height) / 3f, paint);
        }
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(format, 90);
        return data.ToArray();
    }
}
