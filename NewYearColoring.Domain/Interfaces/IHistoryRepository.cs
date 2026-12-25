using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Interfaces
{
    public interface IHistoryRepository
    {
        Task<List<HistoryEntry>> GetByUserAsync(int userId);
        Task AddAsync(HistoryEntry entry);
        Task SaveChangesAsync();
    }
}
