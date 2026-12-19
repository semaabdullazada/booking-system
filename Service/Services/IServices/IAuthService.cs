using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.IServices
{
    public interface IAuthService
    {
        void Register(User user, string confirmPassword);
        User Login(string email, string password);
        void ValidateFullName(string fullName);
        void ValidateEmail(string email);
        void ValidatePassword(string password);
        void ValidateConfirmPassword(string password, string confirmPassword);
        void ValidateEmailFormat(string email);
        void ValidateLoginEmail(string email);
    }
}
