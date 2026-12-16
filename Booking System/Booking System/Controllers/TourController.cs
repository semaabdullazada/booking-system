using Booking_System.Helpers;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Services.IServices;

namespace Booking_System.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;
        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }
        public void Create()
        {
            try
            {
                Tour tour = new Tour
                {
                    Name = InputHelper.ReadString(Messages.EnterName),
                    Destination = InputHelper.ReadString(Messages.EnterDestination),
                    StartDate = InputHelper.ReadDate(Messages.EnterDate),
                    Price = InputHelper.ReadDecimal(Messages.EnterPrice),
                    Capacity = InputHelper.ReadInt(Messages.EnterCapacity),
                };

                _tourService.Create(tour);
                Console.WriteLine(Messages.Successfully);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetAll()
        {
            try
            {
                var tours = _tourService.GetAll();
                if (!tours.Any())
                {
                    Console.WriteLine(Messages.TourNotFound);
                    return;
                }
                foreach (var tour in tours)
                {
                    Console.WriteLine($"ID: {tour.Id}");
                    Console.WriteLine($"Name: {tour.Name}");
                    Console.WriteLine($"Destination: {tour.Destination}");
                    Console.WriteLine($"Start date: {tour.StartDate:dd.MM.yyyy}");
                    Console.WriteLine($"Price: {tour.Price}");
                    Console.WriteLine($"Capacity: {tour.Capacity}");
                    Console.WriteLine("---------------------");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Update()
        {
            try
            {
                int id = InputHelper.ReadInt(Messages.EnterId);
                var existingTour = _tourService.GetById(id);

                Tour tour = new Tour
                {
                    Id = id,
                    Name = InputHelper.ReadString(Messages.EnterName, existingTour.Name),
                    Destination = InputHelper.ReadString(Messages.EnterDestination),
                    StartDate = InputHelper.ReadDate(Messages.EnterDate),
                    Price = InputHelper.ReadDecimal(Messages.EnterPrice),
                    Capacity = InputHelper.ReadInt(Messages.EnterCapacity),
                };

                _tourService.Update(tour);
                Console.WriteLine(Messages.Updated);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void Delete()
        {
            try
            {
                int id = InputHelper.ReadInt(Messages.EnterId);
                _tourService.Delete(id);
                Console.WriteLine(Messages.Delete);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }

        }

        public void Search()
        {
            try
            {
                string keyword = InputHelper.ReadString(Messages.EnterName);
                var tours = _tourService.Search(keyword);

                if (!tours.Any())
                {
                    Console.WriteLine(Messages.CantFind);
                    return;
                }
                foreach (var tour in tours)
                {
                    Console.WriteLine($"ID: {tour.Id} | Name: {tour.Name} | " +
                                      $"Destination: {tour.Destination} | " +
                                      $"Date: {tour.StartDate:dd.MM.yyyy} | " +
                                      $"Price: {tour.Price} | Capacity: {tour.Capacity}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetAvailableSeats()
        {
            try
            {
                int id = InputHelper.ReadInt(Messages.EnterId);
                int availableSeats = _tourService.GetAvailableSeats(id);

                Console.WriteLine($"Available Seats: {availableSeats}");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetMostBookedTours()
        {
            try
            {
                var tours = _tourService.GetMostBookedTours();
                if (!tours.Any())
                {
                    Console.WriteLine(Messages.CantFind);
                    return;
                }
                foreach (var tour in tours)
                {
                    Console.WriteLine($"ID: {tour.Id} | Name: {tour.Name} | " +
                                      $"Destination: {tour.Destination} | " +
                                      $"Price: {tour.Price}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void GetById()
        {
            try
            {
                int id = InputHelper.ReadInt(Messages.EnterId);
                var tour = _tourService.GetById(id);

                Console.WriteLine($"ID: {tour.Id}");
                Console.WriteLine($"Name: {tour.Name}");
                Console.WriteLine($"Destination: {tour.Destination}");
                Console.WriteLine($"Start date: {tour.StartDate:dd.MM.yyyy}");
                Console.WriteLine($"Price: {tour.Price}");
                Console.WriteLine($"Capacity: {tour.Capacity}");

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        public void FilterByDestination()
        {
            try
            {
                string destination = InputHelper.ReadString(Messages.EnterDestination);
                var tours = _tourService.FilterByDestination(destination);

                if( !tours.Any())
                {
                    Console.WriteLine(Messages.CantFind);
                }
                foreach(var tour in tours)
                {
                    Console.WriteLine($"ID: {tour.Id} | Name: {tour.Name} | " +
                                      $"Destination: {tour.Destination} | " +
                                      $"Price: {tour.Price}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
