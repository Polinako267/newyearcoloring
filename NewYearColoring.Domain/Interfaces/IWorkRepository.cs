using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Interfaces
{
    public interface IWorkRepository
    {
        Task<List<UserWork>> GetByUserAsync(int userId);
        Task<UserWork?> GetByIdAsync(int id);
        Task AddAsync(UserWork work);
        Task DeleteAsync(int id);
        Task SaveChangesAsync();
    }
}
