using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Interfaces;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Works
{
    public class WorkService
    {
        private readonly IWorkRepository _works;
        private readonly IAchievementRepository _achievements;

        public WorkService(IWorkRepository works, IAchievementRepository achievements)
        {
            _works = works; _achievements = achievements;
        }

        public async Task<bool> SaveToAccountAsync(int userId, SKBitmap bitmap, string title, int workType) 
        {
            if (userId <= 0) return false;                                       

            using var img = SKImage.FromBitmap(bitmap);
            using var data = img.Encode(SKEncodedImageFormat.Png, 100);

            await _works.AddAsync(new UserWork
            {
                UserId = userId,
                Title = title,
                WorkType = workType,
                ImageData = data.ToArray()
            });

            await CheckAchievementsAsync(userId, workType);                      
            return true;
        }

        public Task<List<UserWork>> GetUserWorksAsync(int userId) => _works.GetByUserAsync(userId);
        public Task DeleteAsync(int id) => _works.DeleteAsync(id);

        private async Task CheckAchievementsAsync(int userId, int workType)
        {
            var all = await _achievements.GetAllAsync();
            var mine = await _achievements.GetByUserAsync(userId);
            var works = await _works.GetByUserAsync(userId);

            var code = workType == 0
                ? (works.Count(w => w.WorkType == 0) >= 10 ? "TEN_COLORINGS" : "FIRST_COLORING")
                : (works.Count(w => w.WorkType == 1) >= 10 ? "TEN_DRAWINGS" : "FIRST_DRAWING");

            var ach = all.FirstOrDefault(a => a.Code == code);
            if (ach is null || mine.Any(m => m.AchievementId == ach.Id)) return;

            await _achievements.AddUserAchievementAsync(new UserAchievement
            {
                UserId = userId,
                AchievementId = ach.Id
            });
        }

        public async Task<(List<Achievement> all, List<int> receivedIds)> GetAchievementsAsync(int userId)
        {
            var all = await _achievements.GetAllAsync();
            var mine = await _achievements.GetByUserAsync(userId);
            return (all, mine.Select(m => m.AchievementId).ToList());
        }
    }
}
