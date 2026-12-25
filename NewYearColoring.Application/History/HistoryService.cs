using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.History
{
    public class HistoryService
    {
        private readonly IHistoryRepository _history;
        private readonly IStatisticsRepository _stats;

        public HistoryService(IHistoryRepository history, IStatisticsRepository stats)
        {
            _history = history; _stats = stats;
        }

        public Task<List<HistoryEntry>> GetHistoryAsync(int userId) => _history.GetByUserAsync(userId);

        public async Task AddEntryAsync(int userId, string type, string description)    
        {
            await _history.AddAsync(new HistoryEntry
            {
                UserId = userId,
                EntryType = type,
                Description = description
            });
        }

        public async Task UpdateStatsAsync(int userId, bool isColoring)                 
        {
            var s = await _stats.GetAsync(userId);
            if (s is null)
            {
                s = new UserStatistics { UserId = userId };
                await _stats.AddAsync(s);
            }

            if (isColoring)
            {
                s.ColoringsCompleted++;
                if (DateTime.Now.Month == 12) s.DecemberColorings++;
            }
            else
            {
                s.DrawingsCreated++;
                if (DateTime.Now.Month == 12) s.DecemberDrawings++;
            }
            await _stats.SaveChangesAsync();
        }

        public async Task<UserStatistics> GetStatsAsync(int userId)                     
        {
            return await _stats.GetAsync(userId) ?? new UserStatistics { UserId = userId };
        }

        public async Task<string> ExportToFileAsync(int userId, string path)            
        {
            var entries = await _history.GetByUserAsync(userId);
            var lines = entries.Select(e =>
                $"{e.CreatedAt:yyyy-MM-dd HH:mm} | {e.EntryType} | {e.Description}");
            await File.WriteAllLinesAsync(path, lines);
            return path;
        }
    }
}
