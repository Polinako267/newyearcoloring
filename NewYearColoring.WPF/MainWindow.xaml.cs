using NewYearColoring.Application.Auth;
using NewYearColoring.WPF.ViewModels;
using NewYearColoring.WPF.ViewModels.Auth;
using NewYearColoring.WPF.Views.Auth;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NewYearColoring.WPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly AuthenticationService _auth;
        public MainWindow(MainViewModel vm, AuthenticationService auth)
        {
            InitializeComponent();
            DataContext = vm;
            _auth = auth;
            vm.ProfileRequested += () => MessageBox.Show("Профиль");
            vm.LoginRequested += () => ShowLogin(vm);
            vm.SettingsRequested += () => {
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
        }
        private void ShowEditor(MainViewModel vm)
        {
            var editorView = new Views.Colorings.EditorView { DataContext = vm.Editor };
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

            loginVm.RegisterRequested += () => {
                ContentHost.Children.Clear();
                ContentHost.Children.Add(registerView);
            };
            registerVm.BackRequested += () => {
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
    }
}