using NewYearColoring.WPF.ViewModels.Colorings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NewYearColoring.WPF.Views.Colorings
{
    /// <summary>
    /// Логика взаимодействия для EditorView.xaml
    /// </summary>
    public partial class EditorView : UserControl
    {
        public EditorView()
        {
            InitializeComponent();
        }
        private void CanvasImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is not EditorViewModel vm || vm.CurrentBitmap is null) return;

            var pos = e.GetPosition(CanvasImage);
            var bmp = vm.CurrentBitmap;

            var scaleX = CanvasImage.ActualWidth / bmp.Width;
            var scaleY = CanvasImage.ActualHeight / bmp.Height;
            var scale = Math.Min(scaleX, scaleY);
            var offsetX = (CanvasImage.ActualWidth - bmp.Width * scale) / 2;
            var offsetY = (CanvasImage.ActualHeight - bmp.Height * scale) / 2;

            var x = (int)((pos.X - offsetX) / scale);
            var y = (int)((pos.Y - offsetY) / scale);

            System.Diagnostics.Debug.WriteLine($"EditorView click {x},{y}");
            vm.HandleClick(x, y);
        }
    }
}
