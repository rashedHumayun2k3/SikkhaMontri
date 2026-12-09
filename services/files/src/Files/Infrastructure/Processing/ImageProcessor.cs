using SkiaSharp;

namespace SikkhaMontri.Files.Infrastructure.Processing;

/// <summary>
/// Re-encodes images (which drops EXIF and any other hidden data), applies the camera rotation first, and makes the
/// thumb_200 and md_800 copies. Never upscales.
/// </summary>
public static class ImageProcessor
{
    private const long MaxPixels = 40_000_000; // refuse decompression bombs

    public sealed record Encoded(byte[] Bytes, int Width, int Height);
    public sealed record Result(Encoded Original, IReadOnlyDictionary<string, Encoded> Variants);

    public static readonly IReadOnlyDictionary<string, int> VariantSizes = new Dictionary<string, int>
    {
        ["thumb_200"] = 200,
        ["md_800"] = 800,
    };

    /// <returns>null when the bytes are not a decodable image of the expected format.</returns>
    public static Result? Process(byte[] input, string contentType)
    {
        using var data = SKData.CreateCopy(input);
        using var codec = SKCodec.Create(data);
        if (codec is null) return null;
        if ((long)codec.Info.Width * codec.Info.Height > MaxPixels) return null;

        using var decoded = SKBitmap.Decode(codec);
        if (decoded is null) return null;
        using var upright = ApplyOrientation(decoded, codec.EncodedOrigin);

        var format = contentType switch
        {
            ContentSniffer.Png => SKEncodedImageFormat.Png,
            ContentSniffer.Webp => SKEncodedImageFormat.Webp,
            _ => SKEncodedImageFormat.Jpeg,
        };

        var original = Encode(upright, format);
        var variants = new Dictionary<string, Encoded>();
        foreach (var (name, size) in VariantSizes)
        {
            using var resized = Fit(upright, size);
            variants[name] = Encode(resized ?? upright, format);
        }
        return new Result(original, variants);
    }

    private static Encoded Encode(SKBitmap bitmap, SKEncodedImageFormat format)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var encoded = image.Encode(format, 85);
        return new Encoded(encoded.ToArray(), bitmap.Width, bitmap.Height);
    }

    /// <summary>Fits inside size × size; null when already small enough.</summary>
    private static SKBitmap? Fit(SKBitmap source, int size)
    {
        var longest = Math.Max(source.Width, source.Height);
        if (longest <= size) return null;
        var scale = (double)size / longest;
        var info = new SKImageInfo(Math.Max(1, (int)Math.Round(source.Width * scale)), Math.Max(1, (int)Math.Round(source.Height * scale)));
        return source.Resize(info, new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));
    }

    private static SKBitmap ApplyOrientation(SKBitmap source, SKEncodedOrigin origin)
    {
        var (w, h) = origin is SKEncodedOrigin.LeftTop or SKEncodedOrigin.RightTop or SKEncodedOrigin.RightBottom or SKEncodedOrigin.LeftBottom
            ? (source.Height, source.Width) : (source.Width, source.Height);
        var result = new SKBitmap(new SKImageInfo(w, h, source.ColorType, source.AlphaType));
        using var canvas = new SKCanvas(result);
        switch (origin)
        {
            case SKEncodedOrigin.TopRight: canvas.Scale(-1, 1, w / 2f, 0); break;
            case SKEncodedOrigin.BottomRight: canvas.RotateDegrees(180, w / 2f, h / 2f); break;
            case SKEncodedOrigin.BottomLeft: canvas.Scale(1, -1, 0, h / 2f); break;
            case SKEncodedOrigin.LeftTop: canvas.Translate(w, 0); canvas.RotateDegrees(90); canvas.Scale(1, -1, 0, w / 2f); break;
            case SKEncodedOrigin.RightTop: canvas.Translate(w, 0); canvas.RotateDegrees(90); break;
            case SKEncodedOrigin.RightBottom: canvas.Translate(w, 0); canvas.RotateDegrees(90); canvas.Scale(-1, -1, h / 2f, w / 2f); break;
            case SKEncodedOrigin.LeftBottom: canvas.Translate(0, h); canvas.RotateDegrees(270); break;
        }
        canvas.DrawBitmap(source, 0, 0);
        return result;
    }
}
