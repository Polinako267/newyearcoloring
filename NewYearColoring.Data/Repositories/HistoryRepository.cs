using Microsoft.EntityFrameworkCore;
using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Data.Repositories
{
    public class HistoryRepository : IHistoryRepository
    {
        private readonly AppDbContext _db;
        public HistoryRepository(AppDbContext db) => _db = db;

        public Task<List<HistoryEntry>> GetByUserAsync(int userId) =>
            _db.HistoryEntries.Where(h => h.UserId == userId)
                              .OrderByDescending(h => h.CreatedAt).ToListAsync();

        public async Task AddAsync(HistoryEntry entry)
        {
            _db.HistoryEntries.Add(entry);
            await _db.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
