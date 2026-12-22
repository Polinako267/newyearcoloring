using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NewYearColoring.WPF.Converters
{
    public class SKBitmapToImageSourceConverter : IValueConverter
    {
        public object? Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is not SKBitmap bmp) return null;

            var info = new SKImageInfo(bmp.Width, bmp.Height, SKColorType.Bgra8888, SKAlphaType.Premul);
            using var converted = new SKBitmap(info);
            using (var canvas = new SKCanvas(converted))
            {
                canvas.DrawBitmap(bmp, 0, 0, new SKSamplingOptions(SKFilterMode.Nearest, SKMipmapMode.None));
                canvas.Flush();
            }

            var bytes = converted.GetPixelSpan().ToArray();
            var wb = new WriteableBitmap(converted.Width, converted.Height, 96, 96, PixelFormats.Bgra32, null);
            wb.WritePixels(new System.Windows.Int32Rect(0, 0, converted.Width, converted.Height),
                bytes, converted.Width * 4, 0);
            return wb;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
            throw new NotImplementedException();
    }
}
