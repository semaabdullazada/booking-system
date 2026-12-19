using Booking_System.Helpers;
using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants; 
using Service.Services.IServices;

namespace Booking_System.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _service;
        public BookingController(IBookingService service)
        {
            _service = service;
        }
        public void Create(int userId)
        {
            try
            {
                Booking booking = new Booking
                {
                    UserId = userId,
                    TourId = InputHelper.ReadInt(Messages.EnterId),
                    SeatCount = InputHelper.ReadInt(Messages.EnterCapacity)
                };

                _service.Create(booking);
                Console.WriteLine(Messages.BookingCreated);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void GetAll()
        {
            try
            {
                var bookings = _service.GetAll();
                if (bookings.Count == 0)
                {
                    Console.WriteLine(Messages.BookingNotFound);
                    return;
                }

                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}");
                    Console.WriteLine($"User ID: {booking.UserId}");
                    Console.WriteLine($"Tour ID: {booking.TourId}");
                    Console.WriteLine($"Seat Count: {booking.SeatCount}");
                    Console.WriteLine("---------------------");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void CancelBooking(int userId)
        {
            try
            {
                int bookingId = InputHelper.ReadInt(Messages.EnterIdToCancel);
                _service.CancelBooking(bookingId, userId);
                Console.WriteLine(Messages.BookingCancelled);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetBookingsByUserId(int userId)
        {
            try
            {
                var bookings = _service.GetBookingsByUserId(userId);
                if (bookings.Count == 0)
                {
                    Console.WriteLine(Messages.BookingNotFound);
                    return;
                }
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}");
                    Console.WriteLine($"User ID: {booking.UserId}");
                    Console.WriteLine($"Tour ID: {booking.TourId}");
                    Console.WriteLine($"Seat Count: {booking.SeatCount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetBookingsByTourId()
        {
            try
            {
                int tourId = InputHelper.ReadInt(Messages.EnterTourId);
                var bookings = _service.GetBookingsByTourId(tourId);
                if (bookings.Count == 0)
                {
                    Console.WriteLine(Messages.BookingNotFound);
                    return;
                }
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}");
                    Console.WriteLine($"User ID: {booking.UserId}");
                    Console.WriteLine($"Tour ID: {booking.TourId}");
                    Console.WriteLine($"Seat Count: {booking.SeatCount}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetBookingByDate()
        {
            try
            {
                DateTime date = InputHelper.ReadDate(Messages.EnterDate);
                var bookings = _service.GetBookingsByDate(date);

                if (bookings.Count == 0)
                {
                    Console.WriteLine(Messages.BookingNotFound);
                    return;
                }
                foreach (var booking in bookings)
                {
                    Console.WriteLine($"Booking ID: {booking.Id}");
                    Console.WriteLine($"User ID: {booking.UserId}");
                    Console.WriteLine($"Tour ID: {booking.TourId}");
                    Console.WriteLine($"Seat Count: {booking.SeatCount}");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete()
        {
            try
            {
                int bookingId = InputHelper.ReadInt(Messages.EnterIdToCancel);
                _service.Delete(bookingId);
                Console.WriteLine(Messages.BookingDeleted);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void Update(int userId)
        {
            try
            {
                int bookingId = InputHelper.ReadInt(Messages.EnterIdToUpdate);
                int seatCount = InputHelper.ReadInt(Messages.EnterCapacity);

                Booking booking = new Booking()
                {
                    Id = bookingId,
                    SeatCount = seatCount
                }; 
                _service.Update(booking, userId);
                Console.WriteLine(Messages.BookingUpdated);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetById()
        {
            try
            {
                int bookingId = InputHelper.ReadInt(Messages.EnterId);
                var booking = _service.GetById(bookingId);
                Console.WriteLine($"ID: {booking.Id}");
                Console.WriteLine($"User ID: {booking.UserId}");
                Console.WriteLine($"Tour ID: {booking.TourId}");
                Console.WriteLine($"Seat Count: {booking.SeatCount}");
                Console.WriteLine($"Status: {booking.Status}");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void SearchBookings()
        {
            try
            {
                string name = InputHelper.ReadString(Messages.EnterCustomerName);

                var bookings = _service.SearchBookings(name);

                foreach (var booking in bookings)
                {
                    Console.WriteLine($"ID: {booking.Id} | " +
                                      $"Customer: {booking.CustomerName} | " +
                                      $"Tour: {booking.Tour.Name} | " +
                                      $"Seats: {booking.SeatCount} | " +
                                      $"Status: {booking.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void FilterBookings()
        {
            try
            {
                Console.WriteLine(Messages.EnterBookingStatus);
                string? input = Console.ReadLine();

                BookingStatus? status = null;

                if (input == "1")
                    status = BookingStatus.Activate;
                else if (input == "2")
                    status = BookingStatus.Cancelled;
                else if (!string.IsNullOrWhiteSpace(input))
                {
                    Console.WriteLine(Messages.InvalidInput);
                    return;
                }

                DateTime? startDate = InputHelper.ReadOptionalDate(Messages.EnterStartDate);
                DateTime? endDate = InputHelper.ReadOptionalDate(Messages.EnterEndDate);

                int sort = InputHelper.ReadInt(Messages.ascAndDesc);

                if (sort != 1 && sort != 2)
                {
                    Console.WriteLine(Messages.InvalidSort);
                    return;
                }

                var bookings = _service.FilterBookings(
                    status, startDate, endDate, (SortDirection)sort);

                if (!bookings.Any())
                {
                    Console.WriteLine(Messages.BookingNotFound);
                    return;
                }

                foreach (var booking in bookings)
                {
                    Console.WriteLine($"ID: {booking.Id} | " +
                                      $"Customer: {booking.CustomerName} | " +
                                      $"Seats: {booking.SeatCount} | " +
                                      $"Status: {booking.Status}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}