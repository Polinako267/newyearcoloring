using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using NewYearColoring.Application.Auth;
using NewYearColoring.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.WPF.ViewModels.Auth
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly AuthenticationService _auth;

        public LoginViewModel(AuthenticationService auth) => _auth = auth;

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _errorMessage = string.Empty;
        public event Action<Domain.Entities.User?>? LoggedIn;
        public event Action? RegisterRequested;

        [RelayCommand]
        private async System.Threading.Tasks.Task LoginAsync()
        {
            ErrorMessage = string.Empty;                                        
            var (result, user) = await _auth.LoginAsync(Login, Password);
            switch (result)
            {
                case AuthResult.Success:
                    LoggedIn?.Invoke(user);                                     
                    break;
                case AuthResult.InvalidCredentials:
                    ErrorMessage = "Неверный логин или пароль";                 
                    break;
            }
        }

        [RelayCommand]
        private void Register() => RegisterRequested?.Invoke();                 

        [RelayCommand]
        private void ContinueAsGuest() => LoggedIn?.Invoke(null);               
    }
}
