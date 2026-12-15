using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.IServices
{
    public interface IAuthService
    {
        void Register(User user, string confirmPassword);
        void Login(string email, string password);

    }
}
