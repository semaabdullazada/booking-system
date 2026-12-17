using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(Booking booking);
        void Update(Booking booking);
        void Delete(int id);
        List<Booking> GetBookingsByTourId(int tourId);
        void CancelBooking(int bookingId);
        List<Booking> GetBookingsByUserId(int userId);
        List<Booking> GetBookingsByDate(DateTime date);
        List<Booking> GetAll();

    }
}
