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
    public class ColoringRepository : IColoringRepository
    {
        private readonly AppDbContext _db;
        public ColoringRepository(AppDbContext db) => _db = db;
        public Task<List<Coloring>> GetAllAsync() =>
            _db.Colorings.Include(c => c.Category).ToListAsync();
        public async Task AddAsync(Coloring coloring)
        {
            _db.Colorings.Add(coloring);
            await _db.SaveChangesAsync();
        }
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
