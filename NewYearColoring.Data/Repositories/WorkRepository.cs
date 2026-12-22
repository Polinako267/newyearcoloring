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
    public class WorkRepository : IWorkRepository
    {
        private readonly AppDbContext _db;
        public WorkRepository(AppDbContext db) => _db = db;

        public Task<List<UserWork>> GetByUserAsync(int userId) =>
            _db.UserWorks.Where(w => w.UserId == userId)
                         .OrderByDescending(w => w.CreatedAt).ToListAsync();

        public Task<UserWork?> GetByIdAsync(int id) =>
            _db.UserWorks.FirstOrDefaultAsync(w => w.Id == id);

        public async Task AddAsync(UserWork work)
        {
            _db.UserWorks.Add(work);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var w = await _db.UserWorks.FindAsync(id);
            if (w is not null) { _db.UserWorks.Remove(w); await _db.SaveChangesAsync(); }
        }

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
