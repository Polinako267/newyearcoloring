using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.Colorings;
using NewYearColoring.Application.Palette;
using NewYearColoring.Domain.Enums;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.ViewModels.Colorings
{
    public partial class DrawingViewModel : ObservableObject
    {
        private readonly DrawingEditorService _editor;
        private readonly PaletteService _palette;
        public NamedColor[] RecentColors => _palette.Recent.ToArray();

        public DrawingViewModel(DrawingEditorService editor, PaletteService palette)
        {
            _editor = editor;
            _palette = palette;
            _editor.NewCanvas();                                          
            CurrentBitmap = _editor.Current;
        }

        [ObservableProperty] private SKBitmap? _currentBitmap;
        [ObservableProperty] private string _currentTool = "Brush";       
        [ObservableProperty] private int _brushSize = 5;                  
        [ObservableProperty] private string _currentShape = "Circle";     
        [ObservableProperty] private byte _alpha = 255;                   
        [ObservableProperty] private string _shapeToDraw = "Line";        
        [ObservableProperty] private NamedColor _currentColor = NamedColors.All[0];
        [ObservableProperty] private string _currentColorName = "Красный";

        public NamedColor[] AllColors => NamedColors.All;                 

        partial void OnCurrentColorChanged(NamedColor value)
        {
            CurrentColorName = value.Name;
            _palette.SetColor(value);
        }
        public event Action? SaveRequested;
        public event Action? PrintRequested;
        public event Action? SaveToAccountRequested;

        [RelayCommand] private void Save() => SaveRequested?.Invoke();
        [RelayCommand] private void Print() => PrintRequested?.Invoke();
        [RelayCommand] private void SaveToAccount() => SaveToAccountRequested?.Invoke();
        [RelayCommand] private void SelectColor(NamedColor c) => CurrentColor = c;
        [RelayCommand] private void SetBrush() => CurrentTool = "Brush";       
        [RelayCommand] private void SetEraser() => CurrentTool = "Eraser";     
        [RelayCommand] private void SetPipette() => CurrentTool = "Pipette";   
        [RelayCommand] private void SetFill() => CurrentTool = "Fill";         
        [RelayCommand] private void SetShape() => CurrentTool = "Shape";       

        [RelayCommand] private void Undo() { _editor.Undo(); CurrentBitmap = _editor.Current?.Copy(); } 
        [RelayCommand] private void Redo() { _editor.Redo(); CurrentBitmap = _editor.Current?.Copy(); }
        [RelayCommand] private void Clear() { _editor.Clear(); CurrentBitmap = _editor.Current?.Copy(); }
        [RelayCommand] private void NewCanvas() { _editor.NewCanvas(); CurrentBitmap = _editor.Current?.Copy(); }

        public void Stroke(int x1, int y1, int x2, int y2)
        {
            BrushShape shape = BrushShape.Circle;
            if (!Enum.TryParse<BrushShape>(CurrentShape, out shape))
            {
                var last = CurrentShape?.Split(':').Last().Trim();
                if (last is not null) Enum.TryParse(last, out shape);
            }

            if (CurrentTool == "Eraser")
                _editor.Erase(x1, y1, x2, y2, BrushSize);
            else
                _editor.Stroke(x1, y1, x2, y2, _palette.Current.ToSk(),
                               BrushSize, shape, Alpha);
            CurrentBitmap = _editor.Current?.Copy();
        }

        public void HandleClick(int x, int y)
        {
            if (CurrentTool == "Pipette")                                 
            {
                var c = _editor.PickColor(x, y);
                var named = NamedColors.All.FirstOrDefault(n =>
                    n.R == c.Red && n.G == c.Green && n.B == c.Blue);
                if (named is not null) CurrentColor = named;
            }
            else if (CurrentTool == "Fill")                               
            {
                _editor.FillRegion(x, y, _palette.Current.ToSk());
                CurrentBitmap = _editor.Current?.Copy();
            }
        }
    }
}
