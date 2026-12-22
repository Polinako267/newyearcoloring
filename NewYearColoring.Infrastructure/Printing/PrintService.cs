using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace NewYearColoring.Infrastructure.Printing
{
    public class PrintService
    {
        public bool PrintBitmap(byte[] pngBytes, string jobName = "Раскраска")
        {
            try
            {
                var dlg = new PrintDialog();
                if (dlg.ShowDialog() != true)
                {
                    MessageBox.Show("Печать отменена");
                    return false;
                }

                using var ms = new MemoryStream(pngBytes);
                var bi = new BitmapImage();
                bi.BeginInit();
                bi.StreamSource = ms;
                bi.CacheOption = BitmapCacheOption.OnLoad;
                bi.EndInit();

                var img = new Image { Source = bi, Stretch = Stretch.Uniform };
                img.Measure(new Size(dlg.PrintableAreaWidth, dlg.PrintableAreaHeight));
                img.Arrange(new Rect(new Point(0, 0), img.DesiredSize));

                dlg.PrintVisual(img, jobName);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка печати: {ex.Message}");
                return false;
            }
        }
    }
}
