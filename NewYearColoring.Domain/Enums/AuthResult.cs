using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NewYearColoring.Domain.Enums
{
    public enum AuthResult
    {
        Success,                
        LoginAlreadyTaken,      
        InvalidLoginFormat,     
        PasswordTooShort,      
        InvalidCredentials
    }
}
