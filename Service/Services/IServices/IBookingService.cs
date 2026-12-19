using Domain.Enums;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Services.IServices
{
    public interface IBookingService
    {
        void Create(Booking booking);
        void Update(Booking booking, int userId);
        void Delete(int id);
        List<Booking> GetBookingsByTourId(int tourId);
        void CancelBooking(int bookingId,int userId);
        List<Booking> GetBookingsByUserId(int userId);
        List<Booking> GetBookingsByDate(DateTime date);
        List<Booking> GetAll();
        Booking GetById(int id);

        List<Booking> SearchBookings(string name);
        List<Booking> FilterBookings(BookingStatus? status, DateTime? startDate, DateTime? endDate, SortDirection sortDirection);
        void ValidateTourId(int tourId);

        int GetAvailableSeats(int tourId);
    }
}
