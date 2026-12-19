using Booking_System.Controllers;
using Booking_System.Menus;
using Repository.Data;
using Repository.Repositories;
using Service.Services;
Console.InputEncoding = System.Text.Encoding.UTF8;
Console.OutputEncoding = System.Text.Encoding.UTF8;

using var context = new AppDbContext();

var tourRepo = new TourRepo(context);
var bookingRepo = new BookingRepo(context);
var userRepo = new UserRepo(context);

var tourController = new TourController(new TourService(tourRepo, bookingRepo));
var bookingController = new BookingController(new BookingService(bookingRepo, tourRepo, userRepo));
var authController = new AuthController(new AuthService(userRepo));

var menu = new Menu(authController, tourController, bookingController);
menu.Run();
