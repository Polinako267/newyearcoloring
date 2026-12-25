using System;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.Colorings;
using NewYearColoring.Application.Palette;
using NewYearColoring.Domain.Enums;
using NewYearColoring.Infrastructure.Audio;
using SkiaSharp;

namespace NewYearColoring.WPF.ViewModels.Colorings;

public partial class DrawingViewModel : ObservableObject
{
    private readonly DrawingEditorService _editor;
    private readonly PaletteService _palette;
    private readonly SoundPlayerService _sound;

    public DrawingViewModel(DrawingEditorService editor, PaletteService palette, SoundPlayerService sound)
    {
        _editor = editor;
        _palette = palette;
        _sound = sound;
        _editor.NewCanvas();
        CurrentBitmap = _editor.Current;
    }

    [ObservableProperty] private SKBitmap? _currentBitmap;
    [ObservableProperty] private string _currentTool = "Brush";
    [ObservableProperty] private int _brushSize = 5;
    [ObservableProperty] private string _currentShape = "Круглая";
    [ObservableProperty] private byte _alpha = 255;
    [ObservableProperty] private string _shapeToDraw = "Линия";
    [ObservableProperty] private NamedColor _currentColor = NamedColors.All[0];
    [ObservableProperty] private string _currentColorName = "Красный";

    public string CurrentToolName => CurrentTool switch
    {
        "Brush" => "Кисть",
        "Eraser" => "Ластик",
        "Pipette" => "Пипетка",
        "Fill" => "Заливка",
        "Shape" => "Фигура",
        _ => "Кисть"
    };

    partial void OnCurrentToolChanged(string value) => OnPropertyChanged(nameof(CurrentToolName));

    public NamedColor[] AllColors => NamedColors.All;
    public NamedColor[] RecentColors => _palette.Recent.ToArray();

    partial void OnCurrentColorChanged(NamedColor value)
    {
        CurrentColorName = value.Name;
        _palette.SetColor(value);
    }

    [RelayCommand]
    private void SelectColor(NamedColor c)
    {
        CurrentColor = c;
        CurrentColorName = c.Name;
        _sound.Play("clic.mp3");
    }

    [RelayCommand]
    private void SelectColorByIndex(object? parameter)
    {
        if (parameter is null) return;
        if (!int.TryParse(parameter.ToString(), out var index)) return;
        if (index >= 0 && index < NamedColors.All.Length)
            SelectColor(NamedColors.All[index]);
    }
    [RelayCommand]
    private void RandomColor()
    {
        var c = _palette.RandomColor();
        CurrentColor = c;
        CurrentColorName = c.Name;
    }
    [RelayCommand] private void SetBrush() => CurrentTool = "Brush";
    [RelayCommand] private void SetEraser() => CurrentTool = "Eraser";
    [RelayCommand] private void SetPipette() => CurrentTool = "Pipette";
    [RelayCommand] private void SetFill() => CurrentTool = "Fill";
    [RelayCommand] private void SetShape() => CurrentTool = "Shape";

    [RelayCommand]
    private void Undo()
    {
        _editor.Undo();
        CurrentBitmap = _editor.Current?.Copy();
    }

    [RelayCommand]
    private void Redo()
    {
        _editor.Redo();
        CurrentBitmap = _editor.Current?.Copy();
    }

    [RelayCommand] private void Clear() { _editor.Clear(); CurrentBitmap = _editor.Current?.Copy(); }

    public event Action? SaveRequested;
    public event Action? PrintRequested;
    public event Action? SaveToAccountRequested;

    [RelayCommand] private void Save() => SaveRequested?.Invoke();
    [RelayCommand] private void Print() => PrintRequested?.Invoke();
    [RelayCommand] private void SaveToAccount() => SaveToAccountRequested?.Invoke();

    public void PlayDrawSound() => _sound.Play("draw.mp3");

    public void Stroke(int x1, int y1, int x2, int y2)
    {
        var shape = CurrentShape switch
        {
            "Круглая" => BrushShape.Circle,
            "Квадратная" => BrushShape.Square,
            _ => BrushShape.Circle
        };

        if (CurrentTool == "Eraser")
            _editor.Erase(x1, y1, x2, y2, BrushSize);
        else
            _editor.Stroke(x1, y1, x2, y2, _palette.Current.ToSk(),
                           BrushSize, shape, Alpha);

        CurrentBitmap = _editor.Current?.Copy();
    }

    public void DrawShape(int x1, int y1, int x2, int y2)
    {
        var shape = ShapeToDraw switch
        {
            "Линия" => ShapeType.Line,
            "Прямоугольник" => ShapeType.Rectangle,
            "Круг" => ShapeType.Circle,
            _ => ShapeType.Line
        };
        _editor.DrawShape(shape, x1, y1, x2, y2, _palette.Current.ToSk(), BrushSize, Alpha);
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
            _sound.Play("zalizca.mp3");
        }
    }
}
