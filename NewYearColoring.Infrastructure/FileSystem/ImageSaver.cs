using System.IO;
using SkiaSharp;

namespace NewYearColoring.Infrastructure.FileSystem;

public class ImageSaver
{
    public static void SavePng(SKBitmap bitmap, string filePath)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite(filePath);
        data.SaveTo(stream);
    }

    public static void SaveJpg(SKBitmap bitmap, string filePath, int quality = 90)
    {
        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Jpeg, quality);
        using var stream = File.OpenWrite(filePath);
        data.SaveTo(stream);
    }
}
