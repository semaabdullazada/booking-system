using Domain.Models;
using Service.Helpers.Constants;
using Service.Interfaces.IRepositories;
using Service.Services.IServices;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace Service.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepo _userRepo;
        public AuthService(IUserRepo userRepo)
        {
            _userRepo = userRepo;
        }

        public void Register(User user, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(user.FullName))
            {
                throw new ArgumentNullException(Messages.UserNameIsNull);
            }
            user.FullName = user.FullName.Trim();
            if(user.FullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length < 2)
            {
                throw new ArgumentException(Messages.InValidFormat);
            }
            if (!Regex.IsMatch(user.FullName, @"^[\p{L} '-]+$"))
            {
                throw new ArgumentException(Messages.IncorrectVersion);
            }


            user.Email = user.Email.Trim().ToLowerInvariant();
            if (string.IsNullOrWhiteSpace(user.Email))
            {
                throw new ArgumentException(Messages.EmailRequired);
            }

            if (!Regex.IsMatch(user.Email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                throw new Exception(Messages.IncorrectVersion);
            }
            if (user.Email == null)
            {
                throw new ArgumentException(Messages.EmailRequired);
            }
            if (_userRepo.GetByEmail(user.Email) != null)
            {
                throw new Exception(Messages.EmailAlreadyExists);
            }


            if (string.IsNullOrWhiteSpace(user.Password))
            {
                throw new Exception(Messages.PasswordRequired);
            }
            if(!Regex.IsMatch(user.Password, @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*[0-9])(?=.*[\p{P}\p{S}]).{8,}$"))
            {
                throw new Exception(Messages.InvalidPassword);
            }
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                throw new Exception(Messages.ConfirmPasswordRequired);
            }
            if (user.Password != confirmPassword)
            {
                throw new Exception(Messages.PasswordMismatch);
            }
            _userRepo.Create(user);
        }

        public User Login(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                throw new Exception(Messages.InvalidLogin);
            }

            email = email.Trim().ToLowerInvariant();
            var user = _userRepo.GetByEmail(email);

            if (user == null || user.Password != password)
            {
                throw new Exception(Messages.InvalidLogin);
            }

            return user;
        }
    }
}
