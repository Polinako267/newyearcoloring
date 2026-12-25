using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.WPF.Services;

namespace NewYearColoring.WPF.ViewModels;

public partial class SettingsViewModel : ObservableObject
{
    private readonly AppState _state;

    public SettingsViewModel(AppState state)
    {
        _state = state;

        SoundEnabled = state.SoundEnabled;
        MusicEnabled = state.MusicEnabled;
        MusicVolume = state.MusicVolume;
        CurrentMelody = state.CurrentMelody;
        Theme = state.Theme;
        
    }

    public Melody[] Melodies => _state.Melodies;

    [ObservableProperty] private bool _soundEnabled;
    [ObservableProperty] private bool _musicEnabled;
    [ObservableProperty] private int _musicVolume;
    [ObservableProperty] private string _currentMelody = string.Empty;
    [ObservableProperty] private string _theme = "NewYear";
   

    partial void OnSoundEnabledChanged(bool value) => _state.SoundEnabled = value;
    partial void OnMusicEnabledChanged(bool value) => _state.MusicEnabled = value;
    partial void OnMusicVolumeChanged(int value) => _state.MusicVolume = value;
    partial void OnCurrentMelodyChanged(string value) => _state.CurrentMelody = value;
    partial void OnThemeChanged(string value)
    {
        _state.Theme = value;
        ThemeManager.ApplyTheme(value);
    }
    

    [RelayCommand]
    private void Reset()
    {
        SoundEnabled = true;
        MusicEnabled = true;
        MusicVolume = 50;
        CurrentMelody = "danny-evo-a-night-of-snow.mp3";
        Theme = "NewYear";
        
    }
}
