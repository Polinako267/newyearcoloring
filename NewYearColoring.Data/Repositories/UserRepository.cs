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
    public class UserRepository(AppDbContext db) : IUserRepository
    {
        private readonly AppDbContext _db = db;

        public Task<User?> GetByLoginAsync(string login) =>
            _db.Users.FirstOrDefaultAsync(u => u.Login == login);
        public Task<User?> GetByIdAsync(int id) =>
            _db.Users.FirstOrDefaultAsync(u => u.Id == id);
        public async Task AddAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }
        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
