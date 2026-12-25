using Microsoft.EntityFrameworkCore;
using NewYearColoring.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users => Set<User>();
        public DbSet<UserSettings> UserSettings => Set<UserSettings>();
        public DbSet<Coloring> Colorings => Set<Coloring>();
        public DbSet<ColoringCategory> ColoringCategories => Set<ColoringCategory>();
        public DbSet<UserWork> UserWorks => Set<UserWork>();
        public DbSet<Achievement> Achievements => Set<Achievement>();
        public DbSet<UserAchievement> UserAchievements => Set<UserAchievement>();
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public DbSet<HistoryEntry> HistoryEntries => Set<HistoryEntry>();
        public DbSet<UserStatistics> UserStatistics => Set<UserStatistics>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>().HasIndex(u => u.Login).IsUnique();
            modelBuilder.Entity<UserSettings>().HasKey(s => s.UserId);
            modelBuilder.Entity<UserAchievement>().HasKey(ua => new { ua.UserId, ua.AchievementId });
            modelBuilder.Entity<Coloring>()
            .HasOne(c => c.Category)
            .WithMany()
            .HasForeignKey(c => c.CategoryId);
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<UserStatistics>().HasKey(s => s.UserId);
        }
    }
}
