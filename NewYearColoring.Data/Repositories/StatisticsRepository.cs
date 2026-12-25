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
    public class StatisticsRepository : IStatisticsRepository
    {
        private readonly AppDbContext _db;
        public StatisticsRepository(AppDbContext db) => _db = db;

        public Task<UserStatistics?> GetAsync(int userId) =>
            _db.UserStatistics.FirstOrDefaultAsync(s => s.UserId == userId);

        public async Task AddAsync(UserStatistics stats)
        {
            _db.UserStatistics.Add(stats);
            await _db.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
