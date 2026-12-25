using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NewYearColoring.Application.Auth;
using NewYearColoring.Application.Colorings;
using NewYearColoring.Application.History;
using NewYearColoring.Application.Palette;
using NewYearColoring.Application.Works;
using NewYearColoring.Data;
using NewYearColoring.Data.Repositories;
using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Interfaces;
using NewYearColoring.Infrastructure.Audio;
using NewYearColoring.WPF.Services;
using NewYearColoring.WPF.ViewModels;
using NewYearColoring.WPF.ViewModels.Auth;
using NewYearColoring.WPF.ViewModels.Colorings;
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
            services.AddScoped<IColoringRepository, ColoringRepository>();
            services.AddScoped<ColoringCatalogService>();

            services.AddSingleton<IWorkRepository, WorkRepository>();
            services.AddSingleton<IAchievementRepository, AchievementRepository>();
            services.AddSingleton<WorkService>();

            services.AddSingleton<IHistoryRepository, HistoryRepository>();
            services.AddSingleton<IStatisticsRepository, StatisticsRepository>();
            services.AddSingleton<HistoryService>();

            services.AddSingleton<AppState>();
            services.AddSingleton<MainViewModel>();
            services.AddSingleton<GalleryViewModel>();
            services.AddSingleton<PaletteService>();
            services.AddSingleton<ColoringEditorService>();
            services.AddSingleton<EditorViewModel>();
            services.AddSingleton<DrawingEditorService>();
            services.AddSingleton<DrawingViewModel>();
            services.AddSingleton<SettingsViewModel>();

            services.AddSingleton<SoundPlayerService>();
            services.AddSingleton<MusicPlayerService>();
            services.AddSingleton<NotificationService>();
            services.AddSingleton<ProgressService>();

            services.AddTransient<MainWindow>();

            _services = services.BuildServiceProvider();
            EventManager.RegisterClassHandler(typeof(System.Windows.Controls.Primitives.ButtonBase),
        System.Windows.Controls.Primitives.ButtonBase.ClickEvent,
        new RoutedEventHandler((s, e) =>
        {
            try
            {
                var sound = _services.GetRequiredService<SoundPlayerService>();
                sound.Play("clic.mp3");
            }
            catch { }
        }));
            using (var scope = _services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                db.Database.EnsureCreated();

                var music = _services.GetRequiredService<MusicPlayerService>();
                var state = _services.GetRequiredService<AppState>();
                music.SetVolume(state.MusicVolume);
                music.Play(state.CurrentMelody);
                var sound = _services.GetRequiredService<SoundPlayerService>();

                state.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(AppState.MusicEnabled))
                        music.SetEnabled(state.MusicEnabled);

                    if (e.PropertyName == nameof(AppState.MusicVolume))
                        music.SetVolume(state.MusicVolume);

                    if (e.PropertyName == nameof(AppState.CurrentMelody))
                        music.Play(state.CurrentMelody);

                    if (e.PropertyName == nameof(AppState.SoundEnabled))
                        sound.SetEnabled(state.SoundEnabled);
                };
                Exit += (_, _) => music.Stop();
                var coloringsRoot = Path.Combine(AppContext.BaseDirectory, "assets", "colorings");
                if (!Directory.Exists(coloringsRoot) ||
                    !Directory.EnumerateFiles(coloringsRoot, "*", SearchOption.AllDirectories).Any())
                {
                    var r = MessageBox.Show(
                        "Папка с раскрасками пуста. Открыть папку?",
                        "Раскраски не найдены",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning);
                    if (r == MessageBoxResult.Yes)
                        System.Diagnostics.Process.Start("explorer.exe", coloringsRoot);
                }

                if (!db.ColoringCategories.Any())
                {
                    db.ColoringCategories.AddRange(
                        new ColoringCategory { Name = "Украшения" },
                        new ColoringCategory { Name = "Дома" },
                        new ColoringCategory { Name = "Животные" },
                        new ColoringCategory { Name = "Ёлки" },
                        new ColoringCategory { Name = "Подарки" });
                    db.SaveChanges();
                }

                if (!db.Colorings.Any())
                {
                    var root = Path.Combine(AppContext.BaseDirectory, "assets", "colorings");
                    var folders = new Dictionary<string, string>
                    {
                        ["ukrasheniya"] = "Украшения",
                        ["doma"] = "Дома",
                        ["zhivotnye"] = "Животные",
                        ["elki"] = "Ёлки",
                        ["podarki"] = "Подарки"
                    };
                    var moods = new[] { "Funny", "Calm", "Fairy", "Frosty" };
                    int index = 0;
                    foreach (var (folder, categoryName) in folders)
                    {
                        var category = db.ColoringCategories.First(c => c.Name == categoryName);
                        var dir = Path.Combine(root, folder);
                        if (!Directory.Exists(dir)) continue;
                        foreach (var file in Directory.GetFiles(dir))
                        {
                            db.Colorings.Add(new Coloring
                            {
                                Title = Path.GetFileNameWithoutExtension(file),
                                FilePath = file,
                                CategoryId = category.Id,
                                Mood = moods[index % moods.Length]
                            });
                            index++;
                        }
                    }
                    db.SaveChanges();
                }

                if (!db.Achievements.Any())
                {
                    db.Achievements.AddRange(
                        new Achievement { Code = "FIRST_COLORING", Title = "Первая раскраска", Description = "Вы закрасили первую раскраску" },
                        new Achievement { Code = "TEN_COLORINGS", Title = "10 раскрасок", Description = "10 раскрасок закрашено" },
                        new Achievement { Code = "FIRST_DRAWING", Title = "Первый рисунок", Description = "Создан первый рисунок" },
                        new Achievement { Code = "TEN_DRAWINGS", Title = "10 рисунков", Description = "Создано 10 рисунков" });
                    db.SaveChanges();
                }
            }

            var main = _services.GetRequiredService<MainWindow>();
            main.Show();
        }
    }
}
