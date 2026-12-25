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

public partial class EditorViewModel : ObservableObject
{
    private readonly ColoringEditorService _editor;
    private readonly PaletteService _palette;
    private readonly SoundPlayerService _sound;
    private string? _originalPath;

    public EditorViewModel(ColoringEditorService editor, PaletteService palette, SoundPlayerService sound)
    {
        _editor = editor;
        _palette = palette;
        _sound = sound;
    }

    [ObservableProperty] private string _currentTool = "Fill";
    [ObservableProperty] private string _currentColorName = "Красный";
    [ObservableProperty] private int _brushSize = 5;
    [ObservableProperty] private int _filledRegions;
    [ObservableProperty] private bool _hasUnsavedChanges;
    [ObservableProperty] private SKBitmap? _currentBitmap;
    [ObservableProperty] private NamedColor _currentColor = NamedColors.All[0];
    [ObservableProperty] private string _selectedFrame = "Без рамки";

    public bool FrameEnabled => SelectedFrame != "Без рамки";
    public string FrameType => SelectedFrame;

    public string CurrentToolName => CurrentTool switch
    {
        "Fill" => "Заливка",
        "Brush" => "Кисть",
        "Eraser" => "Ластик",
        "Pipette" => "Пипетка",
        _ => "Заливка"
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

    [RelayCommand] private void SetFillTool() => CurrentTool = "Fill";
    [RelayCommand] private void SetBrushTool() => CurrentTool = "Brush";
    [RelayCommand] private void SetEraserTool() => CurrentTool = "Eraser";
    [RelayCommand] private void SetPipetteTool() => CurrentTool = "Pipette";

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

    [RelayCommand]
    private void Clear()
    {
        _editor.Clear(_originalPath);
        CurrentBitmap = _editor.Current?.Copy();
        FilledRegions = 0;
        HasUnsavedChanges = false;
    }

    [RelayCommand]
    private void BackToGallery()
    {
        if (HasUnsavedChanges)
        {
            var result = System.Windows.MessageBox.Show(
                "Есть несохранённые изменения. Выйти без сохранения?",
                "Подтверждение",
                System.Windows.MessageBoxButton.YesNo,
                System.Windows.MessageBoxImage.Question);
            if (result != System.Windows.MessageBoxResult.Yes) return;
        }
        BackRequested?.Invoke();
    }

    public event Action? BackRequested;
    public event Action? SaveRequested;
    public event Action? PrintRequested;
    public event Action? SaveToAccountRequested;

    [RelayCommand]
    private void Save()
    {
        SaveRequested?.Invoke();
        HasUnsavedChanges = false;
        _editor.MarkAsSaved();
    }

    [RelayCommand]
    private void Print() => PrintRequested?.Invoke();

    [RelayCommand]
    private void SaveToAccount()
    {
        SaveToAccountRequested?.Invoke();
        HasUnsavedChanges = false;
        _editor.MarkAsSaved();
    }

    public void LoadColoring(string filePath)
    {
        _originalPath = filePath;
        _editor.Load(filePath);
        CurrentBitmap = _editor.Current;
        HasUnsavedChanges = false;
        FilledRegions = 0;
    }

    public void HandleClick(int x, int y)
    {
        switch (CurrentTool)
        {
            case "Fill":
                _editor.SetColor(x, y, _palette.Current.ToSk());
                CurrentBitmap = _editor.Current?.Copy();
                FilledRegions = _editor.FilledRegions;
                HasUnsavedChanges = _editor.HasUnsavedChanges;
                _sound.Play("zalizca.mp3");
                break;

            case "Eraser":
                _editor.SetColor(x, y, SKColors.White);
                CurrentBitmap = _editor.Current?.Copy();
                break;

            case "Pipette":
                var picked = _editor.PickColor(x, y);
                var named = NamedColors.All.FirstOrDefault(c =>
                    c.R == picked.Red && c.G == picked.Green && c.B == picked.Blue);
                if (named is not null) CurrentColor = named;
                break;
        }
    }
}
