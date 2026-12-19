using Booking_System.Helpers;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Services.IServices;
using System.ComponentModel.DataAnnotations;

namespace Booking_System.Controllers
{
    public class AuthController
    {
        private readonly IAuthService _authService;
        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }
        public void Register()
        {
            try
            {
                string fullName = InputHelper.ReadValidated(
                    Messages.EnterFullName, _authService.ValidateFullName);

                string email = InputHelper.ReadValidated(
                    Messages.EnterMail, _authService.ValidateEmail);

                string password = InputHelper.ReadValidated(
                    Messages.EnterPassword, _authService.ValidatePassword);

                string confirmPassword = InputHelper.ReadValidated(
                    Messages.EnterConfirmPassword,
                    input => _authService.ValidateConfirmPassword(password, input));

                User user = new User
                {
                    FullName = fullName,
                    Email = email,
                    Password = password
                };

                _authService.Register(user, confirmPassword);
                Console.WriteLine(Messages.RegisterSuccess);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public User? Login()
        {
            while (true)
            {
                try
                {
                    Console.WriteLine(Messages.EnterMail + " (q to back)");
                    string email = Console.ReadLine() ?? string.Empty;

                    if (email == "q")
                        return null;

                    if (string.IsNullOrWhiteSpace(email))
                    {
                        Console.WriteLine(Messages.InvalidLogin);
                        continue;
                    }

                    Console.WriteLine(Messages.EnterPassword);
                    string password = Console.ReadLine() ?? string.Empty;

                    var user = _authService.Login(email, password);

                    Console.WriteLine(Messages.LoginSuccess);
                    return user;
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return null;
                }
            }
        }
    }
}
