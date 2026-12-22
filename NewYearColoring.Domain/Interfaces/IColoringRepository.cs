using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Interfaces
{
    public interface IColoringRepository
    {
        Task<List<Coloring>> GetAllAsync();
        Task AddAsync(Coloring coloring);
        Task SaveChangesAsync();
    }
}
