using Booking_System.Helpers;
using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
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
                int tourId;

                while (true)
                {
                    if (!InputHelper.TryReadId(Messages.EnterId, out tourId))
                        return;

                    try
                    {
                        _service.ValidateTourId(tourId);

                        if (_service.GetAvailableSeats(tourId) <= 0)
                        {
                            ConsoleHelper.WriteLine(Messages.TourFullyBooked);
                            continue;
                        }

                        break;
                    }
                    catch (NotFoundException ex)
                    {
                        ConsoleHelper.WriteLine(ex.Message);
                    }
                }

                while (true)
                {
                    if (!InputHelper.TryReadId(Messages.EnterSeatCount, out int seatCount))
                        return;

                    try
                    {
                        Booking booking = new Booking
                        {
                            UserId = userId,
                            TourId = tourId,
                            SeatCount = seatCount
                        };

                        _service.Create(booking);
                        ConsoleHelper.Success($"Total price: {booking.TotalPrice:F2} AZN");
                        ConsoleHelper.Success(Messages.BookingCreated);
                        return;
                    }
                    catch (ValidationException ex)
                    {
                        ConsoleHelper.Error(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
        }
        public void GetAll()
        {
            try
            {
                var bookings = _service.GetAll();
                if (bookings.Count == 0)
                {
                    ConsoleHelper.Error(Messages.BookingNotFound);
                    return;
                }

                foreach (var booking in bookings)
                {
                    ConsoleHelper.WriteLine($"Booking ID: {booking.Id}");
                    ConsoleHelper.WriteLine($"User ID: {booking.UserId}");
                    ConsoleHelper.WriteLine($"Tour ID: {booking.TourId}");
                    ConsoleHelper.WriteLine($"Customer Name: {booking.CustomerName}");
                    ConsoleHelper.WriteLine($"Seat Count: {booking.SeatCount}");
                    ConsoleHelper.WriteLine($"Status: {booking.Status}");
                    ConsoleHelper.WriteLine($"Created At: {booking.CreatedAt:dd.MM.yyyy HH:mm}");
                    ConsoleHelper.WriteLine($"Total price: {booking.TotalPrice:F2} AZN");
                    ConsoleHelper.WriteLine($"Updated at: {booking.UpdatedDate?.ToString("dd.MM.yyyy HH:mm") ?? "Not updated"}");
                    ConsoleHelper.WriteLine("---------------------");

                }

            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteLine(ex.Message);
            }
        }

        public void CancelBooking(int userId)
        {
            while (true)
            {
                try
                {
                    if (!InputHelper.TryReadId(Messages.EnterIdToCancel, out int bookingId))
                        return;

                    _service.CancelBooking(bookingId, userId);

                    ConsoleHelper.Success(Messages.BookingCancelled);
                    return;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (ValidationException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.Error(ex.Message);
                    return;
                }
            }
        }

        public void GetBookingsByUserId(int userId)
        {
            try
            {
                var bookings = _service.GetBookingsByUserId(userId);
                if (bookings.Count == 0)
                {
                    ConsoleHelper.WriteLine(Messages.BookingNotFound);
                    return;
                }
                foreach (var booking in bookings)
                {
                    ConsoleHelper.WriteLine($"\nBooking ID: {booking.Id}");
                    ConsoleHelper.WriteLine($"User ID: {booking.UserId}");
                    ConsoleHelper.WriteLine($"Tour ID: {booking.TourId}");
                    ConsoleHelper.WriteLine($"Seat Count: {booking.SeatCount}");
                    ConsoleHelper.WriteLine($"Total Price: {booking.TotalPrice:F2} AZN", ConsoleColor.Yellow);
                    ConsoleHelper.WriteLine($"Status: {booking.Status}\n"); 
                }

            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteLine(ex.Message);
            }
        }

        public void GetBookingsByTourId()
        {
            while (true)
            {
                try
                {
                    if (!InputHelper.TryReadId(Messages.EnterTourId, out int tourId))
                        return;

                    _service.ValidateTourId(tourId);

                    var bookings = _service.GetBookingsByTourId(tourId);

                    if (bookings.Count == 0)
                    {
                        ConsoleHelper.WriteLine(Messages.BookingNotFound);
                        continue;
                    }

                    foreach (var booking in bookings)
                    {
                        ConsoleHelper.WriteLine($"Booking ID: {booking.Id}");
                        ConsoleHelper.WriteLine($"User ID: {booking.UserId}");
                        ConsoleHelper.WriteLine($"Tour ID: {booking.TourId}");
                        ConsoleHelper.WriteLine($"Customer Name: {booking.CustomerName}");
                        ConsoleHelper.WriteLine($"Seat Count: {booking.SeatCount}");
                        ConsoleHelper.WriteLine($"Status: {booking.Status}");
                        ConsoleHelper.WriteLine($"Created At: {booking.CreatedAt:dd.MM.yyyy HH:mm}");
                        ConsoleHelper.WriteLine("---------------------");
                    }

                    return;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.Error(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.Error(ex.Message);
                    return;
                }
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
                    ConsoleHelper.Error(Messages.BookingNotFound);
                    return;
                }
                foreach (var booking in bookings)
                {
                    ConsoleHelper.WriteLine($"Booking ID: {booking.Id}");
                    ConsoleHelper.WriteLine($"User ID: {booking.UserId}");
                    ConsoleHelper.WriteLine($"Tour ID: {booking.TourId}");
                    ConsoleHelper.WriteLine($"Seat Count: {booking.SeatCount}");
                }

            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteLine(ex.Message);
            }
        }

        public void Delete()
        {
            while (true)
            {
                try
                {
                    if (!InputHelper.TryReadId(
                        Messages.EnterId, out int bookingId))
                        return;

                    _service.Delete(bookingId);

                    ConsoleHelper.WriteLine(Messages.BookingDeleted);
                    return;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                    return;
                }
            }
        }
        public void Update(int userId)
        {
            try
            {
                Booking existingBooking;

                while (true)
                {
                    if (!InputHelper.TryReadId(
                        Messages.EnterIdToUpdate, out int bookingId))
                        return;

                    try
                    {
                        existingBooking = _service.GetById(bookingId);

                        if (existingBooking.UserId != userId)
                        {
                            ConsoleHelper.WriteLine(Messages.Unauthorized);
                            continue;
                        }

                        break;
                    }
                    catch (NotFoundException ex)
                    {
                        ConsoleHelper.WriteLine(ex.Message);
                    }
                }

                while (true)
                {
                    if (!InputHelper.TryReadSeatCount(
                        Messages.EnterSeatCount,
                        existingBooking.SeatCount,
                        out int seatCount))
                        return;

                    if (seatCount == existingBooking.SeatCount)
                    {
                        ConsoleHelper.WriteLine(Messages.NoChanges);
                        return;
                    }

                    Booking booking = new Booking
                    {
                        Id = existingBooking.Id,
                        SeatCount = seatCount
                    };

                    try
                    {
                        _service.Update(booking, userId);

                        var updatedBooking = _service.GetById(booking.Id);

                        ConsoleHelper.WriteLine(Messages.BookingUpdated);
                        ConsoleHelper.WriteLine($"Seat count: {updatedBooking.SeatCount}");
                        ConsoleHelper.WriteLine($"Total price: {updatedBooking.TotalPrice:F2} AZN");
                        ConsoleHelper.WriteLine($"Updated at: {updatedBooking.UpdatedDate:dd.MM.yyyy HH:mm}");

                        return;
                    }
                    catch (ValidationException ex)
                    {
                        ConsoleHelper.WriteLine(ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                ConsoleHelper.WriteLine(ex.Message);
            }
        }

        public void GetById()
        {
            while (true)
            {
                try
                {

                    if (!InputHelper.TryReadId(Messages.EnterId, out int id))
                        return;

                    var booking = _service.GetById(id);

                    ConsoleHelper.WriteLine($"Booking ID: {booking.Id}");
                    ConsoleHelper.WriteLine($"User ID: {booking.UserId}");
                    ConsoleHelper.WriteLine($"Tour ID: {booking.TourId}");
                    ConsoleHelper.WriteLine($"Customer Name: {booking.CustomerName}");
                    ConsoleHelper.WriteLine($"Seat Count: {booking.SeatCount}");
                    ConsoleHelper.WriteLine($"Status: {booking.Status}");
                    ConsoleHelper.WriteLine($"Created At: {booking.CreatedAt:dd.MM.yyyy HH:mm}");
                    ConsoleHelper.WriteLine($"Total price: {booking.TotalPrice:F2} AZN");
                    ConsoleHelper.WriteLine($"Updated at: {booking.UpdatedDate?.ToString("dd.MM.yyyy HH:mm") ?? "Not updated"}");
                    return;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                    return;
                }
            }
        }

        public void SearchBookings()
        {
            while (true)
            {
                try
                {
                    string name = InputHelper.ReadString(
                        Messages.EnterCustomerName + " (q to back)");

                    if (name.ToLowerInvariant() == "q")
                        return;

                    var bookings = _service.SearchBookings(name);

                    if (bookings.Count == 0)
                    {
                        ConsoleHelper.WriteLine(Messages.BookingNotFound);
                        continue;
                    }

                    foreach (var booking in bookings)
                    {
                        ConsoleHelper.WriteLine($"ID: {booking.Id} | " +
                                          $"Customer: {booking.CustomerName} | " +
                                          $"Tour: {booking.Tour?.Name} | " +
                                          $"Seats: {booking.SeatCount} | " +
                                          $"Status: {booking.Status}");
                    }

                    return;
                }
                catch (NotFoundException ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    ConsoleHelper.WriteLine(ex.Message);
                    return;
                }
            }
        }

        public void FilterBookings()
        {
            try
            {
                while (true)
                {
                    BookingStatus? status;

                    while (true)
                    {
                        ConsoleHelper.WriteLine(Messages.EnterBookingStatus + " (q to back)");
                        string? input = Console.ReadLine()?.Trim();

                        if (input?.ToLowerInvariant() == "q")
                            return;

                        if (string.IsNullOrWhiteSpace(input))
                        {
                            status = null;
                            break;
                        }

                        if (input == "1")
                        {
                            status = BookingStatus.Activate;
                            break;
                        }

                        if (input == "2")
                        {
                            status = BookingStatus.Cancelled;
                            break;
                        }

                        ConsoleHelper.Error(Messages.InvalidInput);
                    }

                    DateTime? startDate = InputHelper.ReadOptionalDate(
                        Messages.EnterStartDate);

                    DateTime? endDate;

                    while (true)
                    {
                        endDate = InputHelper.ReadOptionalDate(
                            Messages.EnterEndDate);

                        if (startDate.HasValue && endDate.HasValue &&
                            startDate.Value > endDate.Value)
                        {
                            ConsoleHelper.Error("End date cannot be earlier than start date.");
                            continue;
                        }

                        break;
                    }

                    int sort;

                    while (true)
                    {
                        if (!InputHelper.TryReadId(Messages.ascAndDesc, out sort))
                            return;

                        if (sort == 1 || sort == 2)
                            break;

                        ConsoleHelper.WriteLine(Messages.InvalidSort);
                    }

                    var bookings = _service.FilterBookings(
                        status, startDate, endDate, (SortDirection)sort);

                    if (!bookings.Any())
                    {
                        ConsoleHelper.WriteLine(Messages.BookingNotFound);
                        continue;
                    }

                    foreach (var booking in bookings)
                    {
                        ConsoleHelper.WriteLine($"ID: {booking.Id} | " + $"Customer: {booking.CustomerName} | " + $"Seats: {booking.SeatCount} | " + $"Status: {booking.Status}");
                    }

                    return;
                }
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error(ex.Message);
            }
        }
    }
}