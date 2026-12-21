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
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly AuthenticationService _auth;

        public RegisterViewModel(AuthenticationService auth) => _auth = auth;

        [ObservableProperty] private string _login = string.Empty;
        [ObservableProperty] private string _password = string.Empty;
        [ObservableProperty] private string _errorMessage = string.Empty;

        public event Action<Domain.Entities.User?>? Registered;
        public event Action? BackRequested;

        [RelayCommand]
        private async System.Threading.Tasks.Task RegisterAsync()
        {
            ErrorMessage = string.Empty;                                        
            var result = await _auth.RegisterAsync(Login, Password);
            switch (result)
            {
                case AuthResult.Success:
                    var (_, user) = await _auth.LoginAsync(Login, Password);
                    Registered?.Invoke(user);                                   
                    break;
                case AuthResult.LoginAlreadyTaken:
                    ErrorMessage = "Логин уже используется";                    
                    break;
                case AuthResult.InvalidLoginFormat:
                    ErrorMessage = "Логин содержит недопустимые символы";       
                    break;
                case AuthResult.PasswordTooShort:
                    ErrorMessage = "Пароль слишком короткий";                   
                    break;
            }
        }

        [RelayCommand]
        private void Back() => BackRequested?.Invoke();
    }
}
