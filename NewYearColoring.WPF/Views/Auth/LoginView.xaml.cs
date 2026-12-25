using System.Windows;
using System.Windows.Controls;
using NewYearColoring.WPF.ViewModels.Auth;

namespace NewYearColoring.WPF.Views.Auth;

public partial class LoginView : UserControl
{
    public LoginView()
    {
        InitializeComponent();
    }

    private void PasswordBox_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is LoginViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
    }
}
