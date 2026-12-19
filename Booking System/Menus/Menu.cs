using Booking_System.Controllers;
using Booking_System.Helpers;

namespace Booking_System.Menus
{
    public class Menu
    {
        private readonly AuthController _authController;
        private readonly TourController _tourController;
        private readonly BookingController _bookingController;

        public Menu(AuthController authController,
                    TourController tourController,
                    BookingController bookingController)
        {
            _authController = authController;
            _tourController = tourController;
            _bookingController = bookingController;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleHelper.Header("\nTOUR BOOKING SYSTEM");
                Console.WriteLine("──────────────────────────");
                Console.WriteLine("1. Register");
                Console.WriteLine("2. Login");
                Console.WriteLine("0. Exit");
                Console.WriteLine("──────────────────────────");
                Console.Write("Select an option: ");

                switch (Console.ReadLine())
                {
                    case "1":
                        _authController.Register();
                        break;

                    case "2":
                        var user = _authController.Login();

                        if (user != null)
                            Dashboard(user.Id);

                        break;

                    case "0":
                        ConsoleHelper.Header("Thank you for visiting. Goodbye!");
                        return;

                    default:
                        ConsoleHelper.Error("Invalid choice. Enter 0, 1, or 2.");
                        break;
                }
            }
        }

        private void Dashboard(int userId)
        {
            while (true)
            {
                ConsoleHelper.WriteLine("\nDASHBOARD");
                ConsoleHelper.WriteLine("1. Tours\n2. Bookings\n0. Logout");

                switch (Console.ReadLine())
                {
                    case "1": TourMenu(); break;
                    case "2": BookingMenu(userId); break;
                    case "0": ConsoleHelper.Header("You have logged out of the system..."); return;
                    default: ConsoleHelper.Error("Invalid choice. Enter 0,1, or 2.\n"); break;
                }

            }
        }

        private void TourMenu()
        {
            while (true)
            { 

                Console.WriteLine("\nTOUR MENU");
                Console.WriteLine(
                    "1. Create\n2. Get All\n3. Get By ID\n" +
                    "4. Update\n5. Delete\n6. Search\n7. Filter\n" +
                    "8. Available Seats\n9. Most Booked Tours\n0. Back");

                switch (Console.ReadLine())
                {
                    case "1": _tourController.Create(); break;
                    case "2": _tourController.GetAll(); break;
                    case "3": _tourController.GetById(); break;
                    case "4": _tourController.Update(); break;
                    case "5": _tourController.Delete(); break;
                    case "6": _tourController.Search(); break;
                    case "7": _tourController.FilterTours(); break;
                    case "8": _tourController.GetAvailableSeats(); break;
                    case "9": _tourController.GetMostBookedTours(); break;
                    case "0": ConsoleHelper.Header("Returning to dashboard..."); return;

                    default: ConsoleHelper.Error("Invalid choice"); break;
                } 

            }
        }

        private void BookingMenu(int userId)
        {
            while (true)
            { 

                ConsoleHelper.Header("\n BOOKING MENU");
                ConsoleHelper.WriteLine(  
                    "1. Create\n2. Get All\n3. Get By ID\n" +
                    "4. Update\n5. Delete\n6. Get Bookings By Tour\n" +
                    "7. Search\n8. Filter\n9. Cancel Booking\n" +
                    "10. My Bookings\n0. Back");

                switch (Console.ReadLine())
                {
                    case "1": _bookingController.Create(userId); break;
                    case "2": _bookingController.GetAll(); break;
                    case "3": _bookingController.GetById(); break;
                    case "4": _bookingController.Update(userId); break;
                    case "5": _bookingController.Delete(); break;
                    case "6": _bookingController.GetBookingsByTourId(); break;
                    case "7": _bookingController.SearchBookings(); break;
                    case "8": _bookingController.FilterBookings(); break;
                    case "9": _bookingController.CancelBooking(userId); break;
                    case "10": _bookingController.GetBookingsByUserId(userId); break;
                    case "0":  ConsoleHelper.Header("Returning to dashboard...");return;
                    default: ConsoleHelper.Error("Invalid choice\n"); break;
                } 

            }
        }
    }
}