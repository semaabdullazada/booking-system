using Booking_System.Helpers;
using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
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
                string name;

                while (true)
                {
                    name = InputHelper.ReadText(
                        Messages.EnterName + " (q to back)", true);

                    if (name.ToLowerInvariant() == "q")
                        return;

                    try
                    {
                        _tourService.ValidateTourName(name);
                        break;
                    }
                    catch (ValidationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                Tour tour = new Tour
                {
                    Name = name,
                    Destination = InputHelper.ReadText(Messages.EnterDestination),
                    StartDate = InputHelper.ReadFutureDate(Messages.EnterDate),
                    Price = InputHelper.ReadPositiveDecimal(Messages.EnterPrice),
                    Capacity = InputHelper.ReadCapacity(Messages.EnterCapacity)
                };

                _tourService.Create(tour);
                Console.WriteLine(Messages.Successfully);
            }
            catch (Exception ex)
            {
                ConsoleHelper.Error(ex.Message);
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
                    int availableSeats = _tourService.GetAvailableSeats(tour.Id);
                    int bookedSeats = tour.Capacity - availableSeats;

                    Console.WriteLine($"ID: {tour.Id}");
                    Console.WriteLine($"Name: {tour.Name}");
                    Console.WriteLine($"Destination: {tour.Destination}");
                    Console.WriteLine($"Start date: {tour.StartDate:dd.MM.yyyy}");
                    Console.WriteLine($"Price: {tour.Price:F2} AZN");
                    Console.WriteLine($"Capacity: {tour.Capacity}");
                    Console.WriteLine($"Booked Seats: {bookedSeats}");
                    Console.WriteLine($"Available Seats: {availableSeats}");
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
                int id;
                Tour existingTour;

                while (true)
                {
                    if (!InputHelper.TryReadId(Messages.EnterId, out id))
                        return;

                    try
                    {
                        existingTour = _tourService.GetById(id);
                        break;
                    }
                    catch (NotFoundException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                string name;

                while (true)
                {
                    name = InputHelper.ReadText(Messages.EnterName + " (q to back)", true, existingTour.Name);

                    if (name.ToLowerInvariant() == "q")
                        return;

                    try
                    {
                        _tourService.ValidateTourName(name, id);
                        break;
                    }
                    catch (ValidationException ex)
                    {
                        Console.WriteLine(ex.Message);
                    }
                }

                Tour tour = new Tour
                {
                    Id = id,
                    Name = name,
                    Destination = InputHelper.ReadText(Messages.EnterDestination, false, existingTour.Destination),
                    StartDate = InputHelper.ReadFutureDate(Messages.EnterDate, existingTour.StartDate),
                    Price = InputHelper.ReadPositiveDecimal(Messages.EnterPrice, existingTour.Price),
                    Capacity = InputHelper.ReadCapacity(Messages.EnterCapacity, existingTour.Capacity)
                };

                if (tour.Name == existingTour.Name &&
                    tour.Destination == existingTour.Destination &&
                    tour.StartDate == existingTour.StartDate &&
                    tour.Price == existingTour.Price &&
                    tour.Capacity == existingTour.Capacity)
                {
                    Console.WriteLine(Messages.NoChanges);
                    return;
                }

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
            while (true)
            {
                try
                {
                    if (!InputHelper.TryReadId(Messages.EnterId, out int id))
                        return;

                    _tourService.Delete(id);

                    Console.WriteLine(Messages.Delete);
                    return;
                }
                catch (NotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (ValidationException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    return;
                }
            }
        }

        public void Search()
        {
            while (true)
            {
                try
                {
                    string keyword = InputHelper.ReadString(Messages.EnterName);

                    if (keyword.ToLowerInvariant() == "q")
                        return;

                    var tours = _tourService.SearchTours(keyword);

                    if (tours.Count == 0)
                    {
                        Console.WriteLine(Messages.TourNotFound);
                        continue;
                    }

                    foreach (var tour in tours)
                    {
                        Console.WriteLine($"{tour.Id} - {tour.Name} - {tour.Price}");
                    }

                    return;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                }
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
            while (true)
                try
                {
                    if (!InputHelper.TryReadId(Messages.EnterId, out int id))
                        return;


                    var tour = _tourService.GetById(id);

                    Console.WriteLine($"ID: {tour.Id} " +
                        $"Name: {tour.Name} " +
                        $"Destination: {tour.Destination} " +
                        $"Start date: {tour.StartDate:dd.MM.yyyy} " +
                        $"Price: {tour.Price} " +
                        $"Capacity: {tour.Capacity}");

                }
                catch (NotFoundException ex)
                {
                    Console.WriteLine(ex.Message);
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
                decimal? minPrice = InputHelper.ReadOptionalPrice(Messages.EnterMinPrice);
                decimal? maxPrice = InputHelper.ReadOptionalPrice(Messages.EnterMaxPrice, minPrice ?? 0);
                DateTime? startDate = InputHelper.ReadOptionalDate(Messages.EnterStartDate);
                DateTime? endDate = InputHelper.ReadOptionalDate(Messages.EnterEndDate);
                while (startDate.HasValue && endDate.HasValue && endDate.Value < startDate.Value)
                {
                    Console.WriteLine(Messages.InvalidDateRange);
                    endDate = InputHelper.ReadOptionalDate(Messages.EnterEndDate);
                }
                int sort = InputHelper.ReadInt(Messages.ascAndDesc);

                while (sort != 1 && sort != 2)
                {
                    Console.WriteLine(Messages.InvalidSort);
                    sort = InputHelper.ReadInt(Messages.ascAndDesc);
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
