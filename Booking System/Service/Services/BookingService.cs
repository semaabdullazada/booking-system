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
        public BookingService(IBookingRepo bookingRepo, ITourRepo tourRepo,IUserRepo userRepo)
        {
            _bookingRepo = bookingRepo;
            _tourRepo = tourRepo;
            _userRepo = userRepo;
        }
        public void CancelBooking(int bookingId)
        { 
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

                if(user == null)
                {
                throw new Exception(Messages.UserNotFound);
                }

            var tourActive = _bookingRepo.GetAll();
            if(tourActive == null)
            {
                throw new NotFoundException(Messages.CantFind);
            }
            var bookings = _bookingRepo.GetBookingsByTourId(booking.TourId);
            int activeBooking = bookings.Where(b => b.Status == BookingStatus.Activate).
                                Sum(b => b.SeatCount);

            int emptySeats = tour.Capacity - activeBooking;
            if (booking.SeatCount > emptySeats)
            {
                throw new Exception(Messages.NotEnoughSeats);
            }

            booking.Status = BookingStatus.Activate;
            booking.CreatedAt = DateTime.Now;

            _bookingRepo.Create(booking);



        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public void GetAll()
        {
            throw new NotImplementedException();
        }

        public List<Booking> GetBookingsByDate(DateTime date)
        {
            throw new NotImplementedException();
        }

        public void GetBookingsByTourId(int tourId)
        {
            throw new NotImplementedException();
        }

        public List<Booking> GetBookingsByUserId(int userId)
        {
            throw new NotImplementedException();
        }

        public void Update(Booking booking)
        {
            throw new NotImplementedException();
        }
    }
}
