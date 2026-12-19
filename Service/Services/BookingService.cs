using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Interfaces.IRepositories;
using Service.Services.IServices;
namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepo _bookingRepo;
        private readonly ITourRepo _tourRepo;
        private readonly IUserRepo _userRepo;
        public BookingService(IBookingRepo bookingRepo, ITourRepo tourRepo, IUserRepo userRepo)
        {
            _bookingRepo = bookingRepo;
            _tourRepo = tourRepo;
            _userRepo = userRepo;
        }
        public void CancelBooking(int bookingId)
        {
            if (bookingId <= 0)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            var booking = _bookingRepo.GetById(bookingId);
            if (booking == null)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new Exception(Messages.BookingAlreadyCancelled);
            }
            booking.Status = BookingStatus.Cancelled;
            _bookingRepo.Update(booking);

        }

        public void CancelBooking(int bookingId, int userId)
        {
            if (bookingId <= 0)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }

            var booking = _bookingRepo.GetById(bookingId);
            if (booking == null)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            if (booking.UserId != userId)
            {
                throw new UnauthorizedAccessException(Messages.Unauthorized);
            }
            if (booking.Status == BookingStatus.Cancelled)
            {
                throw new Exception(Messages.BookingAlreadyCancelled);
            }
            booking.Status = BookingStatus.Cancelled;
            _bookingRepo.Update(booking);
        }

        public void Create(Booking booking)
        {      
            if (booking == null)
            {
                throw new ArgumentNullException(nameof(booking));
            }

            if (booking.TourId <= 0)
            {
                throw new ArgumentException("Invalid tour ID");
            }
            if (booking.UserId <= 0)
            {
                throw new ArgumentException(Messages.InvalidInput);
            }
            if (booking.SeatCount <= 0)
            {
                throw new ArgumentException(Messages.InvalidInput);
            }

            var tour = _tourRepo.GetById(booking.TourId);
            if (tour == null)
            {
                throw new NotFoundException(Messages.CantFind);
            }
            if (tour.StartDate.Date < DateTime.Today)
            {
                throw new Exception(Messages.PassivVoice);
            }
            var user = _userRepo.GetById(booking.UserId);

            if (user == null)
            {
                throw new NotFoundException(Messages.UserNotFound);
            }

            var tourActive = _bookingRepo.GetAll();
            if (tourActive == null)
            {
                throw new NotFoundException(Messages.CantFind);
            }
            var bookings = _bookingRepo.GetBookingsByTourId(booking.TourId);
            int activeBooking = bookings.Where(b => b.Status == BookingStatus.Activate).
                                Sum(b => b.SeatCount);

            int emptySeats = tour.Capacity - activeBooking;
            if (booking.SeatCount > emptySeats)
            {
                throw new ValidationException(Messages.NotEnoughSeats);
            }

            booking.Status = BookingStatus.Activate;
            booking.CreatedAt = DateTime.Now;
            booking.CustomerName = user.FullName;

            booking.TotalPrice = booking.SeatCount * tour.Price;
            _bookingRepo.Create(booking);

    }

        public void Delete(int id)
        {
            if (id < 0)
            {
                throw new Exception(Messages.bigThanZero);
            }
            var booking = _bookingRepo.GetById(id);
            if(booking == null)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            _bookingRepo.Delete(id);
        }


        public List<Booking> GetAll()
        {
            return _bookingRepo.GetAll();
        }

        public List<Booking> GetBookingsByDate(DateTime date)
        {
            var bookings = _bookingRepo.GetAll();
            var res = bookings.Where(b => b.CreatedAt.Date == date.Date).ToList();

            return res;
        }

        public List<Booking> GetBookingsByTourId(int tourId)
        {
            if (tourId <= 0)
            {
                Console.WriteLine(Messages.InvalidInput);
            }
            var tour = _tourRepo.GetById(tourId);
            if (tour is null)
            {
                Console.WriteLine(Messages.CantFind);
            }
            return _bookingRepo.GetBookingsByTourId(tourId);
        }

        public List<Booking> GetBookingsByUserId(int userId)
        {
            if (userId <= 0)
            {
                throw new ArgumentException(Messages.InvalidInput);
            }
            var user = _userRepo.GetById(userId);
            if (user is null)
            {
                throw new NotFoundException(Messages.UserNotFound);
            }
            return _bookingRepo.GetBookingsByUserId(userId);
        }

        public Booking GetById(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException(Messages.InvalidInput);
            }

            var booking = _bookingRepo.GetById(id);
            if (booking == null)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            return booking;
        }

        public List<Booking> SearchBookings(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException(Messages.InvalidInput);
            }
            var bookings = _bookingRepo.SearchBookings(name);
            if (bookings.Count == 0)
            {
                throw new NotFoundException(Messages.BookingNotFound);
            }
            return bookings;
        }

        public void Update(Booking booking, int userId)
        {
            var existingBookings = GetById(booking.Id);

            if (existingBookings.UserId != userId)
                throw new UnauthorizedAccessException(Messages.Unauthorized);

            if (booking.SeatCount <= 0)
                throw new ValidationException(Messages.BookingMinusError);

            if (existingBookings.Status == BookingStatus.Cancelled)
                throw new ValidationException(Messages.BookingAlreadyCancelled);

            var tour = _tourRepo.GetById(existingBookings.TourId);

            if (tour == null)
                throw new NotFoundException(Messages.CantFind);

            if (tour.StartDate.Date < DateTime.Today)
                throw new ValidationException(Messages.PassivVoice);

            int difference = booking.SeatCount - existingBookings.SeatCount;

            if (difference != 0 && existingBookings.TotalPrice <= 0)
                throw new ValidationException("Booking has no recorded price.");

            if (difference > 0)
            {
                int bookedSeats = _bookingRepo.GetBookingsByTourId(tour.Id)
                    .Where(b => b.Status == BookingStatus.Activate)
                    .Sum(b => b.SeatCount);

                int availableSeats = tour.Capacity - bookedSeats;

                if (difference > availableSeats)
                    throw new ValidationException(Messages.NotEnoughSeats);

                existingBookings.TotalPrice += difference * tour.Price;
            }
            else if (difference < 0)
            {
                decimal averagePrice =
                    existingBookings.TotalPrice / existingBookings.SeatCount;

                existingBookings.TotalPrice += difference * averagePrice;
            }

            existingBookings.TotalPrice = Math.Round(
                existingBookings.TotalPrice, 2, MidpointRounding.AwayFromZero);

            existingBookings.SeatCount = booking.SeatCount;
            existingBookings.UpdatedDate = DateTime.Now;

            _bookingRepo.Update(existingBookings);
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? startDate, DateTime? endDate, SortDirection sortDirection)
        {
            if (startDate.HasValue && endDate.HasValue &&
                startDate.Value.Date > endDate.Value.Date)
            {
                throw new ValidationException(Messages.InvalidDateRange);
            }

            return _bookingRepo.FilterBookings(status, startDate, endDate, sortDirection);
        }

        public void ValidateTourId(int tourId)
        {
            var tour = _tourRepo.GetById(tourId);

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);
        }

        public int GetAvailableSeats(int tourId)
        {
            var tour = _tourRepo.GetById(tourId);

            if (tour == null)
                throw new NotFoundException(Messages.TourNotFound);

            int bookedSeats = _bookingRepo.GetBookingsByTourId(tourId)
                .Where(b => b.Status == BookingStatus.Activate)
                .Sum(b => b.SeatCount);

            return tour.Capacity - bookedSeats;
        }
        
    }
}


