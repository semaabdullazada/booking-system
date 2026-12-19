using Domain.Enums;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Service.Interfaces.IRepositories
{
    public interface IBookingRepo
    {
        void Create(Booking booking);
        void Update(Booking booking);
        List<Booking> GetAll();
        
        Booking GetById(int id);
        void Delete(int id);
        List<Booking> GetBookingsByTourId(int tourId);
        List<Booking> SearchBookings(string name);
        List<Booking> FilterBookings(BookingStatus? status, DateTime? startDate, DateTime? endDate, SortDirection sortDirection);
        List<Booking> GetBookingsByUserId(int userId);

    }
}
