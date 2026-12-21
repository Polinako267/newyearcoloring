using NewYearColoring.Domain.Entities;
using NewYearColoring.Domain.Enums;
using NewYearColoring.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Application.Auth
{
    public class AuthenticationService(IUserRepository users)
    {
        private readonly IUserRepository _users = users;

        private static bool IsValidLogin(string login) =>
            login.Length is >= 3 and <= 20 &&
            login.All(c => (c < 128 && char.IsLetterOrDigit(c)) || c == '_');
        public async Task<AuthResult> RegisterAsync(string login, string password)
        {
            if (!IsValidLogin(login)) return AuthResult.InvalidLoginFormat;    
            if (password.Length < 6) return AuthResult.PasswordTooShort;       
            if (await _users.GetByLoginAsync(login) is not null)
                return AuthResult.LoginAlreadyTaken;                            
            await _users.AddAsync(new User
            {
                Login = login,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password)
            });
            return AuthResult.Success;                                          
        }
        public async Task<(AuthResult result, User? user)> LoginAsync(string login, string password)
        {
            var user = await _users.GetByLoginAsync(login);
            if (user is null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                return (AuthResult.InvalidCredentials, null);                   
            return (AuthResult.Success, user);                                  
        }
    }
}
