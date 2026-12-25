using CommunityToolkit.Mvvm.ComponentModel;
using NewYearColoring.Domain.Entities;

namespace NewYearColoring.WPF.Services;

public partial class AppState : ObservableObject
{
    [ObservableProperty] private User? _currentUser;
    [ObservableProperty] private string _mode = "Coloring";

    [ObservableProperty] private bool _soundEnabled = true;
    [ObservableProperty] private bool _musicEnabled = true;
    [ObservableProperty] private int _musicVolume = 50;
    [ObservableProperty] private string _currentMelody = "danny-evo-a-night-of-snow.mp3";

    [ObservableProperty] private string _theme = "NewYear";


    public Melody[] Melodies { get; } = new[]
    {
        new Melody { File = "danny-evo-a-night-of-snow.mp3", Name = "A Night Of Snow" },
        new Melody { File = "jingle-punks-deck-the-halls-instrumental.mp3", Name = "Deck the Halls" },
        new Melody { File = "kevin-macleod-deck-the-halls-b.mp3", Name = "Deck The Halls B" }
    };

    public bool IsGuest => CurrentUser is null;

    partial void OnCurrentUserChanged(User? value) => OnPropertyChanged(nameof(IsGuest));
}
