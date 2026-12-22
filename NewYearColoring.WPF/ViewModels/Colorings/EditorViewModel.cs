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
    public partial class EditorViewModel : ObservableObject
    {
        private readonly ColoringEditorService _editor;
        private readonly PaletteService _palette;
        public event Action? SaveRequested;
        public event Action? PrintRequested;
        public event Action? SaveToAccountRequested;
        [RelayCommand] private void Save() => SaveRequested?.Invoke();       
        [RelayCommand] private void Print() => PrintRequested?.Invoke();     
        [RelayCommand] private void SaveToAccount() => SaveToAccountRequested?.Invoke();                         
        public EditorViewModel(ColoringEditorService editor, PaletteService palette)
        {
            _editor = editor;
            _palette = palette;
        }

        [ObservableProperty] private string _currentTool = "Fill";          
        [ObservableProperty] private string _currentColorName = "Красный";  
        [ObservableProperty] private int _brushSize = 5;                    
        [ObservableProperty] private int _filledRegions;                    
        [ObservableProperty] private bool _hasUnsavedChanges;              
        [ObservableProperty] private bool _frameEnabled;                    
        [ObservableProperty] private string _frameType = "Классическая";
        [ObservableProperty] private SKBitmap? _currentBitmap;               
        [ObservableProperty] private NamedColor _currentColor = NamedColors.All[0];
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
            _palette.SetColor(c);
            CurrentColorName = c.Name;                                     
        }

        [RelayCommand]
        private void RandomColor()                          
        {
            var c = _palette.RandomColor();
            CurrentColorName = c.Name;
        }

        [RelayCommand] private void SetFillTool() => CurrentTool = "Fill";        
        [RelayCommand] private void SetBrushTool() => CurrentTool = "Brush";      
        [RelayCommand] private void SetEraserTool() => CurrentTool = "Eraser";    
        [RelayCommand] private void SetPipetteTool() => CurrentTool = "Pipette";  

        [RelayCommand] private void Undo() => _editor.Undo();                     
        [RelayCommand] private void Redo() => _editor.Redo();                     
        [RelayCommand] private void Clear() => _editor.Clear();                  
        [RelayCommand] private void FillBackground() => _editor.FillBackground(_palette.Current.ToSk()); 

        [RelayCommand] private void ToggleFrame() => FrameEnabled = !FrameEnabled; 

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
        public void LoadColoring(string filePath)
        {
            _editor.Load(filePath);
            CurrentBitmap = _editor.Current;
            HasUnsavedChanges = false;
            FilledRegions = 0;
        }

        public void HandleClick(int x, int y)
        {
            Console.WriteLine($"Click at {x},{y} tool={CurrentTool}");
            switch (CurrentTool)
            {
                case "Fill":
                    _editor.SetColor(x, y, _palette.Current.ToSk());
                    CurrentBitmap = _editor.Current?.Copy();     
                    FilledRegions = _editor.FilledRegions;
                    HasUnsavedChanges = _editor.HasUnsavedChanges;
                    break;
                case "Eraser":
                    _editor.SetColor(x, y, SKColors.White);               
                    CurrentBitmap = _editor.Current;
                    break;
                case "Pipette":
                    var picked = _editor.PickColor(x, y);                 
                    var named = NamedColors.All.FirstOrDefault(c =>
                        c.R == picked.Red && c.G == picked.Green && c.B == picked.Blue);
                    if (named is not null) CurrentColor = named;
                    break;
                case "Brush":
                    break;
            }
        }
    }
}
