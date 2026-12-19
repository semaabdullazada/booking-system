using Booking_System.Helpers;
using Domain.Enums;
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
                    Destination = InputHelper.ReadString(Messages.EnterDestination, existingTour.Destination),
                    StartDate = InputHelper.ReadDate(Messages.EnterDate, existingTour.StartDate),
                    Price = InputHelper.ReadDecimal(Messages.EnterPrice, existingTour.Price),
                    Capacity = InputHelper.ReadInt(Messages.EnterCapacity, existingTour.Capacity),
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

    
        public void GetById()
        {
            try
            {
                int id = InputHelper.ReadInt(Messages.EnterId);
                var tour = _tourService.GetById(id);

                Console.WriteLine($"ID: {tour.Id}+" +
                    $"Name: {tour.Name} +" +
                    $"Destination: {tour.Destination}" +
                    $"Start date: {tour.StartDate:dd.MM.yyyy}" +
                    $"Price: {tour.Price}" +
                    $"Capacity: {tour.Capacity}");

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
        public void FilterTours()
        {
            try
            {
                string? destination = InputHelper.ReadOptionalString(Messages.EnterOptionalDestination);
                decimal? minPrice = InputHelper.ReadOptionalDecimal(Messages.EnterMinPrice);
                decimal? maxPrice = InputHelper.ReadOptionalDecimal(Messages.EnterMaxPrice);
                DateTime? startDate = InputHelper.ReadOptionalDate(Messages.EnterStartDate);
                DateTime? endDate = InputHelper.ReadOptionalDate(Messages.EnterEndDate);
                int sort = InputHelper.ReadInt(Messages.ascAndDesc);

                if (sort != 1 && sort != 2)
                {
                    Console.WriteLine(Messages.InvalidSort);
                    return;
                }

                SortDirection sortDirec = (SortDirection)sort;

                var tours = _tourService.FilterTours(destination, minPrice, maxPrice, startDate, endDate, sortDirec);

                if (!tours.Any())
                {
                    Console.WriteLine(Messages.CantFind);
                    return;
                }

                foreach (var tour in tours)
                {
                    Console.WriteLine($"ID: {tour.Id} | Name: {tour.Name} | " +
                             $"Destination: {tour.Destination} | " +
                             $"Price: {tour.Price} | Date: {tour.StartDate:dd.MM.yyyy}");
                }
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
                int topCount = InputHelper.ReadInt(Messages.EnterTopCount);
                var tours = _tourService.GetMostBookedTours(topCount);

                if (!tours.Any())
                {
                    Console.WriteLine(Messages.CantFind);
                    return;
                }

                foreach (var tour in tours)
                {
                    int bookedSeats = tour.Capacity -
                        _tourService.GetAvailableSeats(tour.Id);

                    Console.WriteLine($"ID: {tour.Id} | Name: {tour.Name} | " +
                                      $"Booked seats: {bookedSeats}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
    }
