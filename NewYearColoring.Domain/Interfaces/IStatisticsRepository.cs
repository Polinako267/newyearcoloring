using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Interfaces
{
    public interface IStatisticsRepository
    {
        Task<UserStatistics?> GetAsync(int userId);
        Task AddAsync(UserStatistics stats);
        Task SaveChangesAsync();
    }
}
