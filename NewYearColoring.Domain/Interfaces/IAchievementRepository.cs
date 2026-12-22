using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Interfaces
{
    public interface IAchievementRepository
    {
        Task<List<Achievement>> GetAllAsync();
        Task<List<UserAchievement>> GetByUserAsync(int userId);
        Task AddUserAchievementAsync(UserAchievement ua);
        Task SaveChangesAsync();
    }
}
