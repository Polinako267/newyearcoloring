using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.Colorings;
using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Enums;

namespace NewYearColoring.WPF.ViewModels.Colorings
{
    public partial class GalleryViewModel : ObservableObject
    {
        private readonly ColoringCatalogService _catalog;

        public GalleryViewModel(ColoringCatalogService catalog)
        {
            _catalog = catalog;
            _ = LoadAsync();
        }
        public ObservableCollection<Coloring> Items { get; } = new();
        [ObservableProperty] private string _searchQuery = string.Empty;
        [ObservableProperty] private int? _selectedCategoryId;
        [ObservableProperty] private SortType _sort = SortType.ByTitle;
        [ObservableProperty] private Coloring? _selected;
        [ObservableProperty] private int _foundCount;
        [ObservableProperty] private int _randomCountToday;
        [ObservableProperty] private string _randomSource = string.Empty;
        [ObservableProperty] private string _selectedMood = "Funny";

        [RelayCommand]
        private async Task LoadAsync()
        {
            var result = await _catalog.SearchAsync(SearchQuery, SelectedCategoryId, Sort);
            Items.Clear();
            foreach (var c in result) Items.Add(c);
            FoundCount = result.Count;
        }

        partial void OnSearchQueryChanged(string value) => _ = LoadAsync();
        partial void OnSelectedCategoryIdChanged(int? value) => _ = LoadAsync();
        partial void OnSortChanged(SortType value) => _ = LoadAsync();
        public event Action<NewYearColoring.Domain.Entities.Coloring>? ColoringChosen;

        [RelayCommand]
        private void Open(NewYearColoring.Domain.Entities.Coloring c)      
        {
            Selected = c;
            ColoringChosen?.Invoke(c);
        }
        [RelayCommand] private void Select(Coloring coloring) => Selected = coloring;

        [RelayCommand]
        private async Task RandomAsync()
        {
            var c = await _catalog.GetRandomAsync(SelectedCategoryId);
            if (c is null) return;
            Selected = c;
            RandomCountToday++;
            RandomSource = c.Category?.Name ?? "Случайная";
        }

        [RelayCommand]
        private async Task RandomByMoodAsync()
        {
            var mood = Enum.Parse<MoodType>(SelectedMood);
            var c = await _catalog.GetRandomByMoodAsync(mood);
            if (c is null) return;
            Selected = c;
            RandomCountToday++;
            RandomSource = $"{c.Category?.Name ?? "Случайная"} ({SelectedMood})";
        }
    }
}
