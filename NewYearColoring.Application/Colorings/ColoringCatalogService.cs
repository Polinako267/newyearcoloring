using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Enums;
using NewYearColoring.Domain.Interfaces;

namespace NewYearColoring.Application.Colorings;

public class ColoringCatalogService
{
    private readonly IColoringRepository _repo;
    public ColoringCatalogService(IColoringRepository repo) => _repo = repo;

    public async Task<List<Coloring>> SearchAsync(string? query, string? categoryName, SortType sort)
    {
        var all = await _repo.GetAllAsync();

        if (!string.IsNullOrWhiteSpace(query))
            all = all.Where(c => c.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();

        if (!string.IsNullOrWhiteSpace(categoryName) && categoryName != "Все")
            all = all.Where(c => c.Category != null && c.Category.Name == categoryName).ToList();

        all = sort == SortType.ByTitle
            ? all.OrderBy(c => c.Title).ToList()
            : all.OrderByDescending(c => c.CreatedAt).ToList();

        return all;
    }

    public async Task<Coloring?> GetRandomAsync(string? categoryName = null)
    {
        var all = await _repo.GetAllAsync();
        if (!string.IsNullOrWhiteSpace(categoryName) && categoryName != "Все")
            all = all.Where(c => c.Category != null && c.Category.Name == categoryName).ToList();
        if (all.Count == 0) return null;
        return all[Random.Shared.Next(all.Count)];
    }
}
