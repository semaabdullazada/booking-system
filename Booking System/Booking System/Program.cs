using Booking_System.Controllers;
using Repository.Data;
using Repository.Repositories;
using Service.Services;

using var context = new AppDbContext();

var tourRepo = new TourRepo(context);
var bookingRepo = new BookingRepo(context);
var userRepo = new UserRepo(context);

var tourController = new TourController(
    new TourService(tourRepo, bookingRepo));

var bookingController = new BookingController(
    new BookingService(bookingRepo, tourRepo, userRepo));

var authController = new AuthController(
    new AuthService(userRepo));

while (true)
{
    Console.WriteLine("\n=== TOUR BOOKING SYSTEM ===");
    Console.WriteLine("1. Register\n2. Login\n0. Exit");

    switch (Console.ReadLine())
    {
        case "1": authController.Register(); break;
        case "2":
            var user = authController.Login();
            if (user != null) Dashboard(user.Id);
            break;
        case "0": return;
        default: Console.WriteLine("Invalid choice"); break;
    }
}

void Dashboard(int userId)
{
    while (true)
    {
        Console.WriteLine("\n=== DASHBOARD ===");
        Console.WriteLine("1. Tours\n2. Bookings\n0. Logout");

        switch (Console.ReadLine())
        {
            case "1": TourMenu(); break;
            case "2": BookingMenu(userId); break;
            case "0": return;
            default: Console.WriteLine("Invalid choice"); break;
        }
    }
}

void TourMenu()
{
    while (true)
    {
        Console.WriteLine("\n=== TOUR MENU ===");
        Console.WriteLine("1. Create\n2. Get All\n3. Get By ID\n" +
            "4. Update\n5. Delete\n6. Search\n7. Filter\n" +
            "8. Available Seats\n9. Most Booked Tours\n0. Back");

        switch (Console.ReadLine())
        {
            case "1": tourController.Create(); break;
            case "2": tourController.GetAll(); break;
            case "3": tourController.GetById(); break;
            case "4": tourController.Update(); break;
            case "5": tourController.Delete(); break;
            case "6": tourController.Search(); break;
            case "7": tourController.FilterTours(); break;
            case "8": tourController.GetAvailableSeats(); break;
            case "9": tourController.GetMostBookedTours(); break;
            case "0": return;
            default: Console.WriteLine("Invalid choice"); break;
        }
    }
}

void BookingMenu(int userId)
{
    while (true)
    {
        Console.WriteLine("\n=== BOOKING MENU ===");
        Console.WriteLine("1. Create\n2. Get All\n3. Get By ID\n" +
            "4. Update\n5. Delete\n6. Get Bookings By Tour\n" +
            "7. Search\n8. Filter\n9. Cancel Booking\n0. Back");

        switch (Console.ReadLine())
        {
            case "1": bookingController.Create(userId); break;
            case "2": bookingController.GetAll(); break;
            case "3": bookingController.GetById(); break;
            case "4": bookingController.Update(userId); break;
            case "5": bookingController.Delete(); break;
            case "6": bookingController.GetBookingsByTourId(); break;
            case "7": bookingController.SearchBookings(); break;
            case "8": bookingController.FilterBookings(); break;
            case "9": bookingController.CancelBooking(userId); break;
            case "10": bookingController.GetBookingsByUserId(userId); break;
            case "0": return;
            default: Console.WriteLine("Invalid choice"); break;
        }
    }
}