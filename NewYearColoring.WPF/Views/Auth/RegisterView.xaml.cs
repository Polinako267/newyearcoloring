using System.Windows;
using System.Windows.Controls;
using NewYearColoring.WPF.ViewModels.Auth;

namespace NewYearColoring.WPF.Views.Auth;

public partial class RegisterView : UserControl
{
    public RegisterView()
    {
        InitializeComponent();
    }

    private void PasswordBox_Changed(object sender, RoutedEventArgs e)
    {
        if (DataContext is RegisterViewModel vm)
            vm.Password = ((PasswordBox)sender).Password;
    }
}
