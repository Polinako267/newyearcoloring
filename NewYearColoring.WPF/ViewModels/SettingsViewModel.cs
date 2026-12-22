using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.ViewModels
{
    public partial class SettingsViewModel : ObservableObject
    {
        [ObservableProperty] private bool _soundEnabled = true;
        [ObservableProperty] private bool _musicEnabled = true;
        [ObservableProperty] private int _musicVolume = 50;
        [ObservableProperty] private bool _darkTheme = false;
        [ObservableProperty] private int _defaultBrushSize = 5;
        [ObservableProperty] private bool _hintsEnabled = true;

        [RelayCommand]
        private void Reset()
        {
            SoundEnabled = true;
            MusicEnabled = true;
            MusicVolume = 50;
            DarkTheme = false;
            DefaultBrushSize = 5;
            HintsEnabled = true;
        }
    }
}
