using Domain.Models;
using Service.Interfaces.IRepositories;
using Service.Services.IServices;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services
{
    public class BookingService : IBookingService
    {
        private readonly IBookingRepo _bookingRepo;
        public BookingService(IBookingRepo bookingRepo)
        {
            _bookingRepo = bookingRepo;
        }
        public void CancelBooking(int bookingId)
        { 
        }

        public void Create(Booking booking)
        {
          if(booking == null)
            {
                throw new ArgumentException("Invalid booking ID");
            }
            
          if(booking.TourId <= 0)
            {
                throw new ArgumentException("Invalid tour ID");
            }
          if(booking.Id == booking.TourId)
            {
                throw new ArgumentException("Booking ID cannot be the same as Tour ID");
            }
          //if(booking.UserId <= 0)
          //  {
          //      throw new ArgumentException("Invalid user ID");
          //  }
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
