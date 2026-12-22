using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Colorings
{
    public class ColoringEditorService
    {
        private SKBitmap? _current;
        private readonly Stack<SKBitmap> _undo = new();
        private readonly Stack<SKBitmap> _redo = new();
        private int _filledRegions;

        public SKBitmap? Current => _current;
        public bool HasUnsavedChanges { get; private set; }
        public int FilledRegions => _filledRegions;                       

        public void Load(string filePath)
        {
            _current?.Dispose();
            _current = SKBitmap.Decode(filePath);
            _undo.Clear();
            _redo.Clear();
            HasUnsavedChanges = false;
            _filledRegions = 0;
        }

        public void SetColor(int x, int y, SKColor color)                  
        {
            if (_current is null) return;
            if (x < 0 || y < 0 || x >= _current.Width || y >= _current.Height) return;

            var target = _current.GetPixel(x, y);
            if (target == color) return;
            if (IsLine(target)) return;                                    

            PushUndo();
            FloodFill(_current, x, y, target, color);
            HasUnsavedChanges = true;                                      
            _filledRegions++;
        }

        public SKColor PickColor(int x, int y)                             
        {
            if (_current is null || x < 0 || y < 0 || x >= _current.Width || y >= _current.Height)
                return SKColors.White;
            return _current.GetPixel(x, y);
        }

        public void FillBackground(SKColor color)                          
        {
            if (_current is null) return;
            PushUndo();
            var w = _current.Width; var h = _current.Height;
            for (int x = 0; x < w; x++)
                for (int y = 0; y < h; y++)
                    if (_current.GetPixel(x, y) == SKColors.White)
                        _current.SetPixel(x, y, color);
            HasUnsavedChanges = true;
        }

        public void Undo()                                                 
        {
            if (_undo.Count == 0) return;
            _redo.Push(_current!.Copy());
            _current = _undo.Pop();
        }

        public void Redo()                                                 
        {
            if (_redo.Count == 0) return;
            _undo.Push(_current!.Copy());
            _current = _redo.Pop();
        }

        public void Clear()                                               
        {
            if (_current is null) return;
            PushUndo();
        }

        private void PushUndo()
        {
            if (_current is null) return;
            _undo.Push(_current.Copy());
            _redo.Clear();
        }

        private static bool IsLine(SKColor c) => c.Red < 100 && c.Green < 100 && c.Blue < 100 && c.Alpha > 200;
        private static void FloodFill(SKBitmap bmp, int x, int y, SKColor target, SKColor replace)
        {
            var w = bmp.Width;
            var h = bmp.Height;
            if (x < 0 || y < 0 || x >= w || y >= h) return;
            if (bmp.GetPixel(x, y) == replace) return;
            const int tolerance = 40;

            bool Close(SKColor a, SKColor b) =>
                Math.Abs(a.Red - b.Red) <= tolerance &&
                Math.Abs(a.Green - b.Green) <= tolerance &&
                Math.Abs(a.Blue - b.Blue) <= tolerance;

            var stack = new Stack<(int, int)>();
            stack.Push((x, y));

            while (stack.Count > 0)
            {
                var (cx, cy) = stack.Pop();
                if (cx < 0 || cy < 0 || cx >= w || cy >= h) continue;

                var cur = bmp.GetPixel(cx, cy);
                if (!Close(cur, target)) continue;
                if (cur == replace) continue;

                bmp.SetPixel(cx, cy, replace);
                stack.Push((cx + 1, cy));
                stack.Push((cx - 1, cy));
                stack.Push((cx, cy + 1));
                stack.Push((cx, cy - 1));
            }
        }
    }
}
