using NewYearColoring.Domain.Enums;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Colorings
{
    public class DrawingEditorService
    {
        private SKBitmap? _current;
        private readonly Stack<SKBitmap> _undo = new();
        private readonly Stack<SKBitmap> _redo = new();

        public SKBitmap? Current => _current;
        public bool HasUnsavedChanges { get; private set; }

        public void NewCanvas(int width = 800, int height = 600)
        {
            _current = new SKBitmap(width, height);
            using var canvas = new SKCanvas(_current);
            canvas.Clear(SKColors.White);                         
            _undo.Clear();
            _redo.Clear();
            HasUnsavedChanges = false;
        }

        public void Stroke(int x1, int y1, int x2, int y2, SKColor color,
                           int thickness, BrushShape shape, byte alpha)   
        {
            if (_current is null) return;
            PushUndo();
            using var canvas = new SKCanvas(_current);
            using var paint = new SKPaint
            {
                Color = color.WithAlpha(alpha),
                StrokeWidth = thickness,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeCap = shape == BrushShape.Square ? SKStrokeCap.Square : SKStrokeCap.Round
            };
            if (shape == BrushShape.Marker)
            {
                paint.Style = SKPaintStyle.Fill;
                canvas.DrawLine(x1, y1, x2, y2, paint);
            }
            else
            {
                canvas.DrawLine(x1, y1, x2, y2, paint);
            }
            HasUnsavedChanges = true;
        }
        public void Erase(int x1, int y1, int x2, int y2, int thickness)  
        {
            Stroke(x1, y1, x2, y2, SKColors.White, thickness, BrushShape.Circle, 255);
        }

        public void DrawShape(ShapeType type, int x1, int y1, int x2, int y2,
                              SKColor color, int thickness, byte alpha)    
        {
            if (_current is null) return;
            PushUndo();
            using var canvas = new SKCanvas(_current);
            using var paint = new SKPaint
            {
                Color = color.WithAlpha(alpha),
                StrokeWidth = thickness,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke
            };
            switch (type)
            {
                case ShapeType.Line:
                    canvas.DrawLine(x1, y1, x2, y2, paint);
                    break;
                case ShapeType.Rectangle:
                    canvas.DrawRect(Math.Min(x1, x2), Math.Min(y1, y2),
                                    Math.Abs(x2 - x1), Math.Abs(y2 - y1), paint);
                    break;
                case ShapeType.Circle:
                    var r = (float)Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1));
                    canvas.DrawCircle(x1, y1, r, paint);
                    break;
            }
            HasUnsavedChanges = true;
        }

        public void FillRegion(int x, int y, SKColor color)                
        {
            if (_current is null) return;
            PushUndo();
            FloodFill(_current, x, y, color);
            HasUnsavedChanges = true;
        }

        public SKColor PickColor(int x, int y)                             
        {
            if (_current is null || x < 0 || y < 0 ||
                x >= _current.Width || y >= _current.Height) return SKColors.White;
            return _current.GetPixel(x, y);
        }

        public void Undo() { if (_undo.Count == 0) return; _redo.Push(_current!.Copy()); _current = _undo.Pop(); }
        public void Redo() { if (_redo.Count == 0) return; _undo.Push(_current!.Copy()); _current = _redo.Pop(); }

        public void Clear()
        {
            if (_current is null) return;
            PushUndo();
            using var canvas = new SKCanvas(_current);
            canvas.Clear(SKColors.White);
            HasUnsavedChanges = true;
        }

        private void PushUndo()
        {
            if (_current is null) return;
            _undo.Push(_current.Copy());
            _redo.Clear();
        }

        private static void FloodFill(SKBitmap bmp, int x, int y, SKColor replace)
        {
            var target = bmp.GetPixel(x, y);
            if (target == replace) return;
            var w = bmp.Width; var h = bmp.Height;
            var stack = new Stack<(int, int)>();
            stack.Push((x, y));
            while (stack.Count > 0)
            {
                var (cx, cy) = stack.Pop();
                if (cx < 0 || cy < 0 || cx >= w || cy >= h) continue;
                if (bmp.GetPixel(cx, cy) != target) continue;
                bmp.SetPixel(cx, cy, replace);
                stack.Push((cx + 1, cy)); stack.Push((cx - 1, cy));
                stack.Push((cx, cy + 1)); stack.Push((cx, cy - 1));
            }
        }
    }
}
