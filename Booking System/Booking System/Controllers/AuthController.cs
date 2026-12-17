using Domain.Models;
using Service.Helpers.Constants;
using Service.Services.IServices;
using System;
using System.Collections.Generic;
using System.Text;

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
                Console.WriteLine("Enter full name pls");
                string fullName = Console.ReadLine() ?? string.Empty; ;

                Console.WriteLine("Enter email");
                string email = Console.ReadLine() ?? string.Empty; ;

                Console.WriteLine("Enter password pls");
                string password = Console.ReadLine() ?? string.Empty; ;

                Console.WriteLine("confirm password");
                string confirmPasword = Console.ReadLine() ?? string.Empty; ;

                User user = new User();
                user.FullName = fullName;
                user.Email = email;
                user.Password = password;
                _authService.Register(user, confirmPasword);
                Console.WriteLine(Messages.RegisterSuccess);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public User? Login()
        {
            try
            {
                Console.WriteLine(Messages.EnterMail);
                string email= Console.ReadLine() ?? string.Empty; ;

                Console.WriteLine(Messages.EnterMail);
                string pasword = Console.ReadLine() ?? string.Empty; ;
                 
                _authService.Login(email, pasword);
                Console.WriteLine(Messages.LoginSuccess);
                return _authService.Login(email, pasword);

            }
            catch(Exception ex) 
            {
                Console.WriteLine(ex.Message);
                return null;
            }
        }
    }
}
