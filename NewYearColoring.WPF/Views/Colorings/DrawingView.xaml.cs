using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using NewYearColoring.WPF.ViewModels.Colorings;

namespace NewYearColoring.WPF.Views.Colorings;

public partial class DrawingView : UserControl
{
    private bool _drawing;
    private bool _drawingShape;
    private int _lastX, _lastY;
    private int _startX, _startY;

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
            if (vm.CurrentTool == "Shape")
            {
                _startX = _lastX;
                _startY = _lastY;
                _drawingShape = true;
                vm.PlayDrawSound();
                return;
            }
            if (vm.CurrentTool is "Brush" or "Eraser")
            {
                vm.PlayDrawSound();
                vm.Stroke(_lastX, _lastY, _lastX, _lastY);
            }
            else
            {
                vm.HandleClick(_lastX, _lastY);
            }
        }
    }

    private void CanvasImage_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_drawing || _drawingShape) return;
        var pt = ToBitmapPoint(e);
        if (pt is null) return;
        if (DataContext is DrawingViewModel vm)
            vm.Stroke(_lastX, _lastY, pt.Value.x, pt.Value.y);
        _lastX = pt.Value.x;
        _lastY = pt.Value.y;
    }

    private void CanvasImage_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_drawingShape && DataContext is DrawingViewModel vm)
        {
            var pt = ToBitmapPoint(e);
            if (pt is not null)
            {
                vm.PlayDrawSound();                            
                vm.DrawShape(_startX, _startY, pt.Value.x, pt.Value.y);
            }
            _drawingShape = false;
        }
        _drawing = false;
    }
    private void ColorTile_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.Tag is NewYearColoring.Domain.Enums.NamedColor c
            && DataContext is NewYearColoring.WPF.ViewModels.Colorings.DrawingViewModel vm)
        {
            vm.SelectColorCommand.Execute(c);
        }
    }
}
