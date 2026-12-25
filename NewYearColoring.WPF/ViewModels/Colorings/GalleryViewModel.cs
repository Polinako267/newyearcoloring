using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.Colorings;
using NewYearColoring.Domain.Enums;

namespace NewYearColoring.WPF.ViewModels.Colorings;

public partial class GalleryViewModel : ObservableObject
{
    private readonly ColoringCatalogService _catalog;

    public GalleryViewModel(ColoringCatalogService catalog)
    {
        _catalog = catalog;
        _ = LoadAsync();
    }

    public ObservableCollection<NewYearColoring.Domain.Entities.Coloring> Items { get; } = new();

    [ObservableProperty] private string _searchQuery = string.Empty;
    [ObservableProperty] private string _selectedCategory = "Все";
    [ObservableProperty] private SortType _sort = SortType.ByTitle;
    [ObservableProperty] private NewYearColoring.Domain.Entities.Coloring? _selected;
    [ObservableProperty] private int _foundCount;
    [ObservableProperty] private int _randomCountToday;
    [ObservableProperty] private string _randomSource = string.Empty;
    

    public event Action<NewYearColoring.Domain.Entities.Coloring>? ColoringChosen;

    private CancellationTokenSource? _cts;

    [RelayCommand]
    private async Task LoadAsync()
    {
        _cts?.Cancel();
        _cts = new CancellationTokenSource();
        var token = _cts.Token;

        try
        {
            var result = await _catalog.SearchAsync(SearchQuery, SelectedCategory, Sort);

            if (token.IsCancellationRequested) return;

            Items.Clear();
            foreach (var c in result) Items.Add(c);
            FoundCount = result.Count;
        }
        catch (OperationCanceledException) { }
    }

    partial void OnSearchQueryChanged(string value) => _ = LoadAsync();
    partial void OnSelectedCategoryChanged(string value) => _ = LoadAsync();
    partial void OnSortChanged(SortType value) => _ = LoadAsync();

    [RelayCommand]
    private void Open(NewYearColoring.Domain.Entities.Coloring c)
    {
        Selected = c;
        ColoringChosen?.Invoke(c);
    }

    [RelayCommand]
    private async Task RandomAsync()
    {
        var c = await _catalog.GetRandomAsync(SelectedCategory);
        if (c is null) return;
        Selected = c;
        RandomCountToday++;
        RandomSource = c.Category?.Name ?? "Случайная";
        ColoringChosen?.Invoke(c);
    }
}
