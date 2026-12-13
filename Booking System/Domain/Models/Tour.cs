using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Models
{
    public class Tour : BaseEntity
    {
        public string Name { get; set; } 
        public string Destination { get; set; }
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        
    }
}
