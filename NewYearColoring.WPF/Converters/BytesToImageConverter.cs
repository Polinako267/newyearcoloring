using System;
using System.Globalization;
using System.IO;
using System.Windows.Data;
using System.Windows.Media.Imaging;

namespace NewYearColoring.WPF.Converters;

public class BytesToImageConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object p, CultureInfo c)
    {
        if (value is byte[] bytes && bytes.Length > 0)
        {
            using var ms = new MemoryStream(bytes);
            var bi = new BitmapImage();
            bi.BeginInit();
            bi.StreamSource = ms;
            bi.CacheOption = BitmapCacheOption.OnLoad;
            bi.EndInit();
            return bi;
        }
        return null;
    }

    public object ConvertBack(object value, Type targetType, object p, CultureInfo c) =>
        throw new NotImplementedException();
}
