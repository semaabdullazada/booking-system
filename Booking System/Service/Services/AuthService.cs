using Domain.Models;
using Service.Helpers.Constants;
using Service.Interfaces.IRepositories;
using Service.Services.IServices;
using System.ComponentModel.DataAnnotations;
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
            ValidateFullName(user.FullName);
            ValidateEmail(user.Email);
            ValidatePassword(user.Password);
            ValidateConfirmPassword(user.Password, confirmPassword);

            user.FullName = user.FullName.Trim();
            user.Email = user.Email.Trim().ToLowerInvariant();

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

        public void ValidateFullName(string fullName)
        {
            if(string.IsNullOrWhiteSpace(fullName))
            {
                throw new ArgumentException(Messages.UserNameIsNull);
            }
            if (!Regex.IsMatch(fullName.Trim(),@"^[\p{L}]+(?:[-'’][\p{L}]+)*(?: +[\p{L}]+(?:[-'’][\p{L}]+)*)+$"))
            {
                throw new ValidationException(Messages.InValidFormat);
            }
        } 

        public void ValidateEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ValidationException(Messages.EmailRequired);

            email = email.Trim().ToLowerInvariant();

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ValidationException(Messages.IncorrectVersion);

            if (_userRepo.GetByEmail(email) != null)
            {
                throw new ValidationException(Messages.EmailAlreadyExists);
            }
        }

        public void ValidatePassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ValidationException(Messages.PasswordRequired);

            if (!Regex.IsMatch(password, @"^(?=.*\p{Lu})(?=.*\p{Ll})(?=.*[0-9])(?=.*[\p{P}\p{S}]).{8,}$"))
                throw new ValidationException(Messages.InvalidPassword);
        }

        public void ValidateConfirmPassword(string password, string confirmPassword)
        {
            if (string.IsNullOrWhiteSpace(confirmPassword))
                throw new ValidationException(Messages.ConfirmPasswordRequired);

            if (password != confirmPassword)
                throw new ValidationException(Messages.PasswordMismatch);
        }
    }
} 