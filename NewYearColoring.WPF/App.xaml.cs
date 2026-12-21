using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewYearColoring.Application.Auth;
using NewYearColoring.Data;
using NewYearColoring.Data.Repositories;
using NewYearColoring.Domain.Interfaces;
using NewYearColoring.WPF.Services;
using NewYearColoring.WPF.ViewModels;
using NewYearColoring.WPF.ViewModels.Auth;
using System.IO;
using System.Windows;

namespace NewYearColoring.WPF
{
    public partial class App : System.Windows.Application
    {
        private ServiceProvider _services = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            var services = new ServiceCollection();

            var dbPath = Path.Combine(AppContext.BaseDirectory, "NewYearColoring.db");
            services.AddDbContext<AppDbContext>(o => o.UseSqlite($"Data Source={dbPath}"));
            services.AddScoped<IUserRepository, UserRepository>();
            services.AddScoped<AuthenticationService>();

            services.AddSingleton<AppState>();
            services.AddSingleton<MainViewModel>();
            services.AddTransient<MainWindow>();

            _services = services.BuildServiceProvider();

            using (var scope = _services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();
            }

            var main = _services.GetRequiredService<MainWindow>();
            main.Show();
        }
    }
}


