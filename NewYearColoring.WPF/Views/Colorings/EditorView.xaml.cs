using NewYearColoring.WPF.Services;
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
    public partial class EditorView : UserControl
    {
        private Point _panStart;
        private bool _panning;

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

            vm.HandleClick(x, y);
        }

        private void CanvasImage_MouseMove(object sender, MouseEventArgs e)
        {
            if (DataContext is EditorViewModel vm)
                CanvasImage.Cursor = CursorProvider.ForTool(vm.CurrentTool);

            if (_panning && e.LeftButton == MouseButtonState.Pressed)
            {
                var cur = e.GetPosition(this);
                var dx = cur.X - _panStart.X;
                var dy = cur.Y - _panStart.Y;
                _panStart = cur;
                
            }
        }

        private void CanvasImage_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                _panning = true;
                _panStart = e.GetPosition(this);
                CanvasImage.CaptureMouse();
            }
        }

        private void CanvasImage_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton == MouseButton.Middle)
            {
                _panning = false;
                CanvasImage.ReleaseMouseCapture();
            }
        }
        private void ColorTile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement fe && fe.Tag is NewYearColoring.Domain.Enums.NamedColor c
                && DataContext is NewYearColoring.WPF.ViewModels.Colorings.EditorViewModel vm)
            {
                vm.SelectColorCommand.Execute(c);
            }
        }
    }
}
