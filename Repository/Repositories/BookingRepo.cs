using Domain.Enums;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Data;
using Service.Interfaces.IRepositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Repositories
{
    public class BookingRepo : IBookingRepo
    {
        private readonly AppDbContext _context;
        public BookingRepo(AppDbContext context)
        {
         _context = context;   
        }
        public void Create(Booking booking)
        {
            _context.Bookings.Add(booking);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var booking = GetById(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
                _context.SaveChanges();
            }
        }

        public List<Booking> GetAll()
        {
            return _context.Bookings.Include(b=>b.Tour).ToList();
        }

        public List<Booking> GetBookingsByTourId(int tourId)
        {
            return _context.Bookings.Where(b=>b.TourId == tourId).ToList();
        }

        public Booking? GetById(int id)
        {
            return _context.Bookings.Include(b => b.Tour).FirstOrDefault(b => b.Id == id);
        }

        public List<Booking> SearchBookings(string name)
        {
            return _context.Bookings.Include(b => b.Tour).Where(b => b.CustomerName.Contains(name)).ToList();
        }

        public void Update(Booking booking)
        {
            _context.Update(booking);
            _context.SaveChanges();
        }

        public List<Booking> FilterBookings(BookingStatus? status, DateTime? startDate, DateTime? endDate, SortDirection sortDirection)
        {
            IQueryable<Booking> bookings = _context.Bookings;

            if (status.HasValue)
            {
                bookings = bookings.Where(b => b.Status == status.Value);
            }

            if (startDate.HasValue)
            {
                bookings = bookings.Where(b => b.CreatedAt.Date >= startDate.Value.Date);
            }

            if (endDate.HasValue)
            {
                bookings = bookings.Where(b => b.CreatedAt.Date <= endDate.Value.Date);
            }

            if (sortDirection == SortDirection.ASC)
            {
                bookings = bookings.OrderBy(b => b.SeatCount);
            }
            else
            {
                bookings = bookings.OrderByDescending(b => b.SeatCount);
            }

            return bookings.ToList();
        }
        public List<Booking> GetBookingsByUserId(int userId)
        {
            return _context.Bookings
                .Include(b => b.Tour)
                .Where(b => b.UserId == userId)
                .ToList();
        }
    }
}
