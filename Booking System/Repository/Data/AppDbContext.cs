using Domain.Models;
using Microsoft.EntityFrameworkCore;
    
namespace Repository.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Tour> Tour { get; set; }
        public DbSet<User> User { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
                @"Server=.\SQLEXPRESS;Database=BookingSystemDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }


    }
}
