using NewYearColoring.Application.Auth;
using NewYearColoring.Application.Works;
using NewYearColoring.WPF.ViewModels;
using NewYearColoring.WPF.ViewModels.Auth;
using NewYearColoring.WPF.Views.Auth;
using System;
using System.Windows;
using System.Windows.Controls;

namespace NewYearColoring.WPF
{
    public partial class MainWindow : Window
    {
        private readonly AuthenticationService _auth;
        private readonly WorkService _works;

        public MainWindow(MainViewModel vm, AuthenticationService auth, WorkService works)
        {
            InitializeComponent();
            DataContext = vm;
            _auth = auth;
            _works = works;

            vm.ProfileRequested += () =>
            {
                var profileVm = new ProfileViewModel(vm.State);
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
                    DataContext = new NewYearColoring.WPF.ViewModels.SettingsViewModel()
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
            vm.Editor.PrintRequested += () => PrintCurrent(vm.Editor.CurrentBitmap);
            vm.Editor.SaveToAccountRequested += () => SaveToAccount(vm, vm.Editor.CurrentBitmap, 0);

            vm.Drawing.SaveRequested += () => SaveCurrent(vm, vm.Drawing.CurrentBitmap, "Рисунок");
            vm.Drawing.PrintRequested += () => PrintCurrent(vm.Drawing.CurrentBitmap);
            vm.Drawing.SaveToAccountRequested += () => SaveToAccount(vm, vm.Drawing.CurrentBitmap, 1);
        }

        private void ShowDrawing(MainViewModel vm)
        {
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.DrawingView { DataContext = vm.Drawing });
        }

        private void ShowEditor(MainViewModel vm)
        {
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.EditorView { DataContext = vm.Editor });
        }

        private void ShowGallery(MainViewModel vm)
        {
            ContentHost.Children.Clear();
            ContentHost.Children.Add(new Views.Colorings.GalleryView { DataContext = vm.Gallery });
        }

        private void ShowLogin(MainViewModel vm)
        {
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
            if (bmp is null) return;
            var dlg = new Microsoft.Win32.SaveFileDialog
            {
                Filter = "PNG (*.png)|*.png|JPG (*.jpg)|*.jpg",
                FileName = $"{prefix}_{DateTime.Now:yyyy-MM-dd_HH-mm}.png"
            };
            if (dlg.ShowDialog() != true) return;
            var saver = new NewYearColoring.Infrastructure.FileSystem.ImageSaver();
            if (dlg.FilterIndex == 1) Infrastructure.FileSystem.ImageSaver.SavePng(bmp, dlg.FileName);
            else Infrastructure.FileSystem.ImageSaver.SaveJpg(bmp, dlg.FileName);
            vm.StatusHint = $"Сохранено: {dlg.FileName}";
        }

        private void PrintCurrent(SkiaSharp.SKBitmap? bmp)
        {
            if (bmp is null) return;
            using var img = SkiaSharp.SKImage.FromBitmap(bmp);
            using var data = img.Encode(SkiaSharp.SKEncodedImageFormat.Png, 100);
            var printer = new NewYearColoring.Infrastructure.Printing.PrintService();
            var ok = printer.PrintBitmap(data.ToArray());
            if (ok) MessageBox.Show("Отправлено на печать");
        }

        private async void SaveToAccount(MainViewModel vm, SkiaSharp.SKBitmap? bmp, int workType)
        {
            if (bmp is null) return;
            if (vm.State.CurrentUser is null)
            {
                MessageBox.Show("Чтобы сохранить в Мои работы, войдите в аккаунт.");
                return;
            }

            var title = workType == 0 ? "Раскраска" : "Рисунок";
            await _works.SaveToAccountAsync(vm.State.CurrentUser.Id, bmp, title, workType);
            MessageBox.Show("Сохранено в Мои работы");
        }
    }
}
