using Domain.Enums;
using Domain.Models;
using Service.Helpers.Constants;
using Service.Helpers.Exceptions;
using Service.Interfaces.IRepositories;
using Service.Services.IServices;
namespace Service.Services
{
    public class TourService : ITourService
    {
        private readonly ITourRepo _tourRepo;
        private readonly IBookingRepo _bookingRepo;
        public void ValidateTour(Tour tour)
        {
            ValidateTourName(tour.Name, tour.Id);

            tour.Name = tour.Name.Trim();

            if (string.IsNullOrWhiteSpace(tour.Destination))
            {
                throw new NotFoundException("Destination cannot be empty");
            }

            if (tour.Capacity <= 0 || tour.Capacity > 1000)
            {
                throw new ValidationException(Messages.InvalidTourCapacity);
            }

            if (tour.Price <= 0)
            {
                throw new ValidationException("Price must be greater than zero");
            }

            if (tour.StartDate.Date < DateTime.Today)
            {
                throw new NotFoundException("Start date cannot be in the past");
            }
        }
        public TourService(ITourRepo tourRepo, IBookingRepo bookingRepo)
        {
            _tourRepo = tourRepo;
            _bookingRepo = bookingRepo;
        }
        
        public void Create(Tour tour)
        {
            ValidateTour(tour);
            _tourRepo.Create(tour);
        }

        public void Delete(int id)
        {
            GetById(id);

            var bookings = _bookingRepo.GetBookingsByTourId(id);

            if (bookings.Any())
            {
                throw new ValidationException(Messages.TourHasBookings);
            }

            _tourRepo.Delete(id);
        }

        public List<Tour> GetAll()
        {
            return _tourRepo.GetAll();
        }

        public Tour GetById(int id)
        {
            if (id <=0)
            {
                throw new ValidationException("Invalid Tour id");
            }
            var tour = _tourRepo.GetById(id);
            if (tour == null)
            {
                throw new NotFoundException("Tour not found");
            }
            return tour;
        }

        public void Update(Tour tour)
        {
            var existingTour = GetById(tour.Id);
            ValidateTour(tour);
            
            var bookedSeats = _bookingRepo.GetBookingsByTourId(tour.Id).Where(b => b.Status == BookingStatus.Activate).Sum(b => b.SeatCount);

            if (tour.Capacity < bookedSeats)
            {
                throw new ValidationException("Capacity cannot be less than booked seats");
            }
            existingTour.Capacity = tour.Capacity;
            existingTour.Name = tour.Name;
            existingTour.Destination = tour.Destination;
            existingTour.Price = tour.Price;
            existingTour.StartDate = tour.StartDate;
            _tourRepo.Update(existingTour);           
        }

        public List<Tour> SearchTours(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                throw new ValidationException(Messages.SearchKeywordRequired);

            keyword = keyword.Trim();

            return _tourRepo.GetAll()
                .Where(t => t.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase) ||
                            t.Destination.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<Tour> FilterByDestination(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
            {
                throw new ArgumentException(Messages.DestinationRequired);
            }
            return _tourRepo.FilterByDestination(destination);
        }

        public int GetAvailableSeats(int TourId)
        {
            var tour = _tourRepo.GetById(TourId);
            if (tour == null)
            {
                throw new NotFoundException(Messages.TourNotFound);
            }
            int bookedSeats = _bookingRepo.GetAll().Where(b=>b.TourId == TourId && b.Status == BookingStatus.Activate).Sum(b=>b.SeatCount);
            return tour.Capacity - bookedSeats;
        }

        public List<Tour> GetMostBookedTours(string mostBooked)
        {
            var tour = _tourRepo.GetAll();
            var reserve = _bookingRepo.GetAll().Where(r => r.Status == BookingStatus.Activate);
            return tour.OrderByDescending(t => reserve.Where(r=>r.TourId==t.Id).Sum(r=>r.SeatCount)).ToList();

        }

        public List<Tour> FilterTours(string? destination, decimal? minPrice, decimal? maxPrice, DateTime? startDate, DateTime? endDate, SortDirection sortDirection)
        {
            if(minPrice.HasValue && maxPrice.HasValue && minPrice.Value > maxPrice.Value)
            {
                throw new ValidationException(Messages.PriceExc);
            }
            if (startDate.HasValue && endDate.HasValue && startDate.Value > endDate.Value)
            {
                throw new ValidationException(Messages.dateExc);
            }

            IEnumerable<Tour> tours = _tourRepo.GetAll();
            if(!string.IsNullOrWhiteSpace(destination))
            {
                tours = tours.Where(t => t.Destination.Equals(destination, StringComparison.OrdinalIgnoreCase));
            }
            if(minPrice.HasValue)
            {
                tours = tours.Where(t => t.Price >= minPrice.Value);
            }
            if (maxPrice.HasValue)
            {
                tours = tours.Where(t=>t.Price<=maxPrice.Value);
            }
            if (startDate.HasValue)
            {
                tours = tours.Where(t=>t.StartDate.Date>=startDate.Value.Date);
            }
            if (endDate.HasValue)
            {
                tours = tours.Where(t => t.StartDate.Date <= endDate.Value.Date);
            }
            if (sortDirection == SortDirection.ASC)
            {
                tours=tours.OrderBy(t => t.Price);
            }
            else
            {
                tours = tours.OrderByDescending(t => t.Price);            }

            return tours.ToList();
        }

    
         

        List<Tour> ITourService.GetMostBookedTours(int topCount)
        {
            if (topCount <= 0)
            {
                throw new ValidationException(Messages.bigThanZero);
            }

            var tours = _tourRepo.GetAll();

            var bookings = _bookingRepo.GetAll()
                .Where(b => b.Status == BookingStatus.Activate);

            return tours.OrderByDescending(t => bookings
                .Where(b => b.TourId == t.Id)
                .Sum(b => b.SeatCount))
                .Take(topCount)
                .ToList();
        }

        public void ValidateTourName(string name, int tourId = 0)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ValidationException("Tour name cannot be empty");

            bool exists = _tourRepo.GetAll().Any(t =>
                t.Id != tourId &&
                t.Name.Trim().Equals(name.Trim(),
                    StringComparison.OrdinalIgnoreCase));

            if (exists)
                throw new ValidationException(Messages.TourAlreadyExists);
        }
    }
    
}
