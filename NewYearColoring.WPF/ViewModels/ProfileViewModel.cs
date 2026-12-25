using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.History;
using NewYearColoring.Application.Works;
using NewYearColoring.Domain.Entities;
using NewYearColoring.WPF.Services;

namespace NewYearColoring.WPF.ViewModels;

public partial class ProfileViewModel : ObservableObject
{
    private readonly AppState _state;
    private readonly WorkService _works;
    private readonly HistoryService _history;

    public ProfileViewModel(AppState state, WorkService works, HistoryService history)
    {
        _state = state;
        _works = works;
        _history = history;
        _ = LoadAsync();
    }

    public string UserName => _state.CurrentUser?.Login ?? "Гость";

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private string _filter = "Все";
    [ObservableProperty] private ObservableCollection<UserWork> _worksList = new();
    [ObservableProperty] private ObservableCollection<Achievement> _achievements = new();

    public ObservableCollection<UserWork> Works => WorksList;

    public event Action? LogoutRequested;

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (_state.CurrentUser is null) return;
        var works = await _works.GetUserWorksAsync(_state.CurrentUser.Id);

        if (Filter == "Раскраски") works = works.Where(w => w.WorkType == 0).ToList();
        else if (Filter == "Рисунки") works = works.Where(w => w.WorkType == 1).ToList();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
            works = works.Where(w => w.Title.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase)).ToList();

        WorksList.Clear();
        foreach (var w in works) WorksList.Add(w);
        await LoadAchievementsAsync();
    }

    private async Task LoadAchievementsAsync()
    {
        if (_state.CurrentUser is null) return;

        var (all, received) = await _works.GetAchievementsAsync(_state.CurrentUser.Id);

        Achievements.Clear();
        foreach (var a in all.Where(a => received.Contains(a.Id)))
            Achievements.Add(a);
    }

    partial void OnSearchQueryChanged(string value) => _ = LoadAsync();
    partial void OnFilterChanged(string value) => _ = LoadAsync();

    [RelayCommand]
    private void Logout()
    {
        _state.CurrentUser = null;
        LogoutRequested?.Invoke();
    }

    [RelayCommand]
    private async Task DeleteWork(UserWork work)
    {
        await _works.DeleteAsync(work.Id);
        WorksList.Remove(work);
    }

    [RelayCommand]
    private void OpenWork(UserWork work)
    {
        System.Windows.MessageBox.Show($"Открыть: {work.Title}");
    }
}
