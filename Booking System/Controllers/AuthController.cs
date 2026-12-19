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
                if (!InputHelper.TryReadValidated(
                    Messages.EnterFullName,
                    _authService.ValidateFullName, out string fullName))
                    return;

                if (!InputHelper.TryReadValidated(
                    Messages.EnterMail,
                    _authService.ValidateEmail, out string email))
                    return;

                if (!InputHelper.TryReadValidated(
                    Messages.EnterPassword,
                    _authService.ValidatePassword, out string password))
                    return;

                if (!InputHelper.TryReadValidated(
                    Messages.EnterConfirmPassword,
                    input => _authService.ValidateConfirmPassword(password, input),
                    out string confirmPassword))
                    return;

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

                    _authService.ValidateLoginEmail(email);

                    while (true)
                    {
                        Console.WriteLine(Messages.EnterPassword + " (q to back)");
                        string password = Console.ReadLine() ?? string.Empty;

                        if (password == "q")
                            return null;

                        try
                        {
                            var user = _authService.Login(email, password);

                            Console.WriteLine(Messages.LoginSuccess);
                            return user;
                        }
                        catch (ValidationException ex)
                        {
                            ConsoleHelper.Error(ex.Message);
                        }
                    }
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.Error(ex.Message);
                    return null;
                }
            }
        }
    }
}
