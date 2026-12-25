using NewYearColoring.WPF.Controls;
using NewYearColoring.Application.Auth;
using NewYearColoring.Application.History;
using NewYearColoring.Application.Works;
using NewYearColoring.Infrastructure.Audio;
using NewYearColoring.WPF.Services;
using NewYearColoring.WPF.ViewModels;
using NewYearColoring.WPF.ViewModels.Auth;
using NewYearColoring.WPF.Views.Auth;
using System;
using System.Windows;

namespace NewYearColoring.WPF
{
    public partial class MainWindow : Window
    {
        private readonly AuthenticationService _auth;
        private readonly WorkService _works;
        private readonly SoundPlayerService _sound;
        private readonly HistoryService _history;
        private readonly ProgressService _progress;
        private readonly NotificationService _notify;

        public MainWindow(MainViewModel vm, AuthenticationService auth, WorkService works,
                          HistoryService history, SoundPlayerService sound,
                          ProgressService progress, NotificationService notify)
        {
            InitializeComponent();
            DataContext = vm;

            _auth = auth;
            _works = works;
            _sound = sound;
            _history = history;
            _progress = progress;
            _notify = notify;
            var state = vm.State;
            _progress.VisibilityChanged += show =>
            {
                if (show)
                {
                    var overlay = new ProgressOverlay();
                    ContentHost.Children.Add(overlay);
                }
                else
                {
                    for (int i = ContentHost.Children.Count - 1; i >= 0; i--)
                    {
                        if (ContentHost.Children[i] is ProgressOverlay)
                            ContentHost.Children.RemoveAt(i);
                    }
                }
            };

            vm.ProfileRequested += () =>
            {
                var profileVm = new ProfileViewModel(vm.State, _works, _history);
                var wnd = new Views.ProfileWindow { Owner = this, DataContext = profileVm };
                profileVm.LogoutRequested += () =>
                {
                    wnd.Close();
                    ShowLogin(vm);
                };
                wnd.ShowDialog();
            };

            vm.LoginRequested += () => ShowLogin(vm);

            vm.SettingsRequested += () =>
            {
                var wnd = new Views.SettingsWindow
                {
                    Owner = this,
                    DataContext = new SettingsViewModel(vm.State)
                };
                wnd.ShowDialog();
            };

            vm.Gallery.ColoringChosen += coloring =>
            {
                vm.Editor.LoadColoring(coloring.FilePath);
                ShowEditor(vm);
            };

            vm.Editor.BackRequested += () => ShowGallery(vm);

            vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == nameof(MainViewModel.Mode))
                {
                    if (vm.Mode == "Drawing")
                        ShowDrawing(vm);
                    else
                        ShowGallery(vm);
                }
            };

            vm.Editor.SaveRequested += () => SaveCurrent(vm, vm.Editor.CurrentBitmap, "Раскраска");
            vm.Editor.PrintRequested += () => PrintCurrent(vm, vm.Editor.CurrentBitmap);
            vm.Editor.SaveToAccountRequested += () => SaveToAccount(vm, vm.Editor.CurrentBitmap, 0);

            vm.Drawing.SaveRequested += () => SaveCurrent(vm, vm.Drawing.CurrentBitmap, "Рисунок");
            vm.Drawing.PrintRequested += () => PrintCurrent(vm, vm.Drawing.CurrentBitmap);
            vm.Drawing.SaveToAccountRequested += () => SaveToAccount(vm, vm.Drawing.CurrentBitmap, 1);
        }

        private void ShowDrawing(MainViewModel vm)
        {
            TopBar.Visibility = Visibility.Visible;
            ModeBar.Visibility = Visibility.Visible;
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.DrawingView { DataContext = vm.Drawing });
        }

        private void ShowEditor(MainViewModel vm)
        {
            TopBar.Visibility = Visibility.Visible;
            ModeBar.Visibility = Visibility.Visible;
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.EditorView { DataContext = vm.Editor });
        }

        private void ShowGallery(MainViewModel vm)
        {
            TopBar.Visibility = Visibility.Visible;
            ModeBar.Visibility = Visibility.Visible;
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.GalleryView { DataContext = vm.Gallery });
        }

        private void ShowLogin(MainViewModel vm)
        {
            TopBar.Visibility = Visibility.Collapsed;
            ModeBar.Visibility = Visibility.Collapsed;
            var loginVm = new LoginViewModel(_auth);
            var registerVm = new RegisterViewModel(_auth);

            var loginView = new LoginView { DataContext = loginVm };
            var registerView = new RegisterView { DataContext = registerVm };

            loginVm.RegisterRequested += () =>
            {
                ContentHost.Children.Clear();
                ContentHost.Children.Add(registerView);
            };

            registerVm.BackRequested += () =>
            {
                ContentHost.Children.Clear();
                ContentHost.Children.Add(loginView);
            };

            loginVm.LoggedIn += user =>
            {
                vm.State.CurrentUser = user;
                ShowGallery(vm);
            };

            registerVm.Registered += user =>
            {
                vm.State.CurrentUser = user;
                ShowGallery(vm);
            };

            ContentHost.Children.Clear();
            ContentHost.Children.Add(loginView);
        }

        private void SaveCurrent(MainViewModel vm, SkiaSharp.SKBitmap? bmp, string prefix)
        {
            var frame = vm.Editor.FrameEnabled;
            var frameType = vm.Editor.FrameType;
            if (bmp is null) return;

            SkiaSharp.SKBitmap toSave = bmp;
            if (frame)
                toSave = DrawFrame(bmp, frameType);

            try
            {
                var dlg = new Microsoft.Win32.SaveFileDialog
                {
                    Filter = "PNG (*.png)|*.png|JPG (*.jpg)|*.jpg",
                    FileName = $"{prefix}_{DateTime.Now:yyyy-MM-dd_HH-mm}.png"
                };
                if (dlg.ShowDialog() != true) return;

                var saver = new NewYearColoring.Infrastructure.FileSystem.ImageSaver();
                if (dlg.FilterIndex == 1) saver.SavePng(toSave, dlg.FileName);
                else saver.SaveJpg(toSave, dlg.FileName);

                vm.StatusHint = $"Сохранено: {dlg.FileName}";
            }
            finally
            {
                if (!ReferenceEquals(toSave, bmp)) toSave.Dispose();
            }
        }

        private void PrintCurrent(MainViewModel vm, SkiaSharp.SKBitmap? bmp)
        {
            var frame = vm.Editor.FrameEnabled;
            var frameType = vm.Editor.FrameType;
            if (bmp is null) return;


            SkiaSharp.SKBitmap toPrint = bmp;
            if (frame)
                toPrint = DrawFrame(bmp, frameType);

            try
            {
                using var img = SkiaSharp.SKImage.FromBitmap(toPrint);
                using var data = img.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
                var printer = new NewYearColoring.Infrastructure.Printing.PrintService();
                var ok = printer.PrintBitmap(data.ToArray());
                if (ok)
                {
                    _notify.Show("Отправлено на печать");
                }
                else
                {
                    _sound.Play("error.mp3");
                }
            }
            finally
            {
                if (!ReferenceEquals(toPrint, bmp)) toPrint.Dispose();
            }
        }

        private async void SaveToAccount(MainViewModel vm, SkiaSharp.SKBitmap? bmp, int workType)
        {
            var frame = vm.Editor.FrameEnabled;
            var frameType = vm.Editor.FrameType;
            if (bmp is null) return;
            if (vm.State.CurrentUser is null)
            {
                _notify.ShowError("Чтобы сохранить в Мои работы, войдите в аккаунт.");
                _sound.Play("error.mp3");
                return;
            }

            

            SkiaSharp.SKBitmap toSave = bmp;
            if (frame)
                toSave = DrawFrame(bmp, frameType);

            _progress.Show();
            try
            {
                var title = workType == 0 ? "Раскраска" : "Рисунок";
                var ach = await _works.SaveToAccountAsync(vm.State.CurrentUser.Id, toSave, title, workType);

                await _history.AddEntryAsync(vm.State.CurrentUser.Id,
                    workType == 0 ? "Coloring" : "Drawing",
                    $"Сохранено: {title}");
                await _history.UpdateStatsAsync(vm.State.CurrentUser.Id, workType == 0);

                vm.StatusHint = $"Статистика обновлена: {title}";

                if (ach is not null)
                    _notify.Show($"Достижение получено: {ach}");
                else
                    _notify.Show("Сохранено в Мои работы");
            }
            finally
            {
                _progress.Hide();
                if (!ReferenceEquals(toSave, bmp)) toSave.Dispose();
            }
        }
        private static SkiaSharp.SKBitmap DrawFrame(SkiaSharp.SKBitmap source, string frameType)
        {
            var copy = source.Copy();
            using var canvas = new SkiaSharp.SKCanvas(copy);

            int w = copy.Width, h = copy.Height;
            int margin = Math.Min(w, h) / 40;
            float thickness = Math.Max(4, Math.Min(w, h) / 100f);

            using var paint = new SkiaSharp.SKPaint
            {
                Style = SkiaSharp.SKPaintStyle.Stroke,
                StrokeWidth = thickness,
                IsAntialias = true
            };

            switch (frameType)
            {
                case "Снежинки":
                    paint.Color = SkiaSharp.SKColors.White;
                    paint.PathEffect = SkiaSharp.SKPathEffect.CreateDash(new float[] { thickness * 2, thickness }, 0);
                    canvas.DrawRoundRect(margin, margin, w - 2 * margin, h - 2 * margin,
                                         margin / 2, margin / 2, paint);
                    paint.PathEffect = null;
                    paint.Style = SkiaSharp.SKPaintStyle.Fill;
                    var r = thickness * 1.5f;
                    canvas.DrawCircle(margin + r, margin + r, r, paint);
                    canvas.DrawCircle(w - margin - r, margin + r, r, paint);
                    canvas.DrawCircle(margin + r, h - margin - r, r, paint);
                    canvas.DrawCircle(w - margin - r, h - margin - r, r, paint);
                    break;

                case "Звёзды":
                    paint.Color = new SkiaSharp.SKColor(200, 40, 40);
                    canvas.DrawRect(margin, margin, w - 2 * margin, h - 2 * margin, paint);
                    paint.Style = SkiaSharp.SKPaintStyle.Stroke;
                    float s = thickness * 2;
                    void Star(float cx, float cy)
                    {
                        canvas.DrawLine(cx - s, cy, cx + s, cy, paint);
                        canvas.DrawLine(cx, cy - s, cx, cy + s, paint);
                    }
                    Star(margin + s, margin + s);
                    Star(w - margin - s, margin + s);
                    Star(margin + s, h - margin - s);
                    Star(w - margin - s, h - margin - s);
                    break;

                default: 
                    paint.Color = new SkiaSharp.SKColor(201, 162, 39);
                    canvas.DrawRect(margin, margin, w - 2 * margin, h - 2 * margin, paint);
                    break;
            }

            return copy;
        }
    }
}
