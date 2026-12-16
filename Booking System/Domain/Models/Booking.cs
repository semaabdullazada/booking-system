using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Booking : BaseEntity
    {
        public int TourId { get; set; }
        public string CustomerName { get; set; }
        public int UserId {  get; set; }
        public User User { get; set; }

        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Activate;
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public Tour Tour { get; set; } = null!;
    }
}
