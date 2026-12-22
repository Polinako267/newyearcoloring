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
    public class AchievementRepository : IAchievementRepository
    {
        private readonly AppDbContext _db;
        public AchievementRepository(AppDbContext db) => _db = db;

        public Task<List<Achievement>> GetAllAsync() => _db.Achievements.ToListAsync();
        public Task<List<UserAchievement>> GetByUserAsync(int userId) =>
            _db.UserAchievements.Where(ua => ua.UserId == userId).ToListAsync();

        public async Task AddUserAchievementAsync(UserAchievement ua)
        {
            _db.UserAchievements.Add(ua);
            await _db.SaveChangesAsync();
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
