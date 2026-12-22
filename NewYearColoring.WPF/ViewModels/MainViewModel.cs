using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.WPF.Services;
using NewYearColoring.WPF.ViewModels.Colorings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace NewYearColoring.WPF.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        public DrawingViewModel Drawing { get; }
        private readonly AppState _state;
        public AppState State => _state;

        [ObservableProperty] private string _mode = "Coloring";             
        [ObservableProperty] private string _statusHint = string.Empty;     
        [ObservableProperty] private string _daysToNewYear = string.Empty;  
        [ObservableProperty] private double _contentOpacity = 1.0;          

        public event Action? ProfileRequested;                              
        public event Action? LoginRequested;                                
        public event Action? SettingsRequested;
        public GalleryViewModel Gallery { get; }
        public EditorViewModel Editor { get; }
        public MainViewModel(AppState state, GalleryViewModel gallery, EditorViewModel editor, DrawingViewModel drawing)
        {
            _state = state;
            Gallery = gallery;
            Editor = editor;
            Drawing = drawing;
            Mode = state.Mode;
            UpdateStatusHint();
            UpdateDaysToNewYear();
        }

        partial void OnModeChanged(string value)
        {
            _state.Mode = value;
            UpdateStatusHint();
            FadeIn();                                                       
        }

        [RelayCommand] private void SetColoringMode() => Mode = "Coloring";  
        [RelayCommand] private void SetDrawingMode() => Mode = "Drawing";    

        [RelayCommand] private void OpenProfile() => ProfileRequested?.Invoke();   
        [RelayCommand] private void OpenLogin() => LoginRequested?.Invoke();       
        [RelayCommand] private void OpenSettings() => SettingsRequested?.Invoke(); 

        private void UpdateStatusHint()
        {
            StatusHint = Mode == "Coloring"
                ? "Выберите раскраску, затем цвет и нажмите на область"      
                : "Выберите цвет и нарисуйте что-нибудь";                    
        }

        private void UpdateDaysToNewYear()
        {
            var now = DateTime.Now;
            var next = new DateTime(now.Year + 1, 1, 1);                     
            var days = (next - now).Days;
            DaysToNewYear = $"До Нового года: {days} дн.";
        }

        private async void FadeIn()                                          
        {
            ContentOpacity = 0;
            for (int i = 0; i <= 10; i++)
            {
                ContentOpacity = i / 10.0;
                await System.Threading.Tasks.Task.Delay(15);
            }
        }
    }
}
