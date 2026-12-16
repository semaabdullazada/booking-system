using Booking_System.Helpers;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Services;
using Service.Services.IServices;
using System;
using System.Collections.Generic;
using System.Text;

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
                    Id = userId,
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

        }
    }
}
