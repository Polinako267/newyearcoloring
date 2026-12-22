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
    /// Логика взаимодействия для DrawingView.xaml
    /// </summary>
    public partial class DrawingView : UserControl
    {
        private bool _drawing;
        private int _lastX, _lastY;
        public DrawingView()
        {
            InitializeComponent();
        }
        private (int x, int y)? ToBitmapPoint(MouseEventArgs e)
        {
            if (DataContext is not DrawingViewModel vm || vm.CurrentBitmap is null) return null;
            var pos = e.GetPosition(CanvasImage);
            var bmp = vm.CurrentBitmap;
            var scaleX = CanvasImage.ActualWidth / bmp.Width;
            var scaleY = CanvasImage.ActualHeight / bmp.Height;
            var scale = Math.Min(scaleX, scaleY);
            var offsetX = (CanvasImage.ActualWidth - bmp.Width * scale) / 2;
            var offsetY = (CanvasImage.ActualHeight - bmp.Height * scale) / 2;
            return ((int)((pos.X - offsetX) / scale), (int)((pos.Y - offsetY) / scale));
        }
        private void CanvasImage_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var pt = ToBitmapPoint(e);
            if (pt is null) return;
            _drawing = true;
            _lastX = pt.Value.x;
            _lastY = pt.Value.y;

            if (DataContext is DrawingViewModel vm)
            {
                if (vm.CurrentTool is "Brush" or "Eraser")
                    vm.Stroke(_lastX, _lastY, _lastX, _lastY);
                else
                    vm.HandleClick(_lastX, _lastY);
            }
        }
        private void CanvasImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (!_drawing) return;
            var pt = ToBitmapPoint(e);
            if (pt is null) return;
            if (DataContext is DrawingViewModel vm)
                vm.Stroke(_lastX, _lastY, pt.Value.x, pt.Value.y);
            _lastX = pt.Value.x;
            _lastY = pt.Value.y;
        }
        private void CanvasImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e) => _drawing = false;
    }
}
