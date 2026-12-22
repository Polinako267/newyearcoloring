using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Enums;
using NewYearColoring.Domain.Interfaces;

namespace NewYearColoring.Application.Colorings
{
    public class ColoringCatalogService
    {
        private readonly IColoringRepository _repo;
        public ColoringCatalogService(IColoringRepository repo) => _repo = repo;

        public async Task<List<Coloring>> SearchAsync(string? query, int? categoryId, SortType sort)
        {
            var all = await _repo.GetAllAsync();
            if (!string.IsNullOrWhiteSpace(query))
                all = all.Where(c => c.Title.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
            if (categoryId is not null)
                all = all.Where(c => c.CategoryId == categoryId).ToList();
            all = sort == SortType.ByTitle
                ? all.OrderBy(c => c.Title).ToList()
                : all.OrderByDescending(c => c.CreatedAt).ToList();
            return all;
        }

        public async Task<Coloring?> GetRandomAsync(int? categoryId = null)
        {
            var all = await _repo.GetAllAsync();
            if (categoryId is not null)
                all = all.Where(c => c.CategoryId == categoryId).ToList();
            if (all.Count == 0) return null;
            return all[Random.Shared.Next(all.Count)];
        }

        public async Task<Coloring?> GetRandomByMoodAsync(MoodType mood)
        {
            var all = await _repo.GetAllAsync();
            var matching = all.Where(c => c.Mood == mood.ToString()).ToList();
            if (matching.Count == 0) matching = all;
            return matching.Count == 0 ? null : matching[Random.Shared.Next(matching.Count)];
        }
    }
}
