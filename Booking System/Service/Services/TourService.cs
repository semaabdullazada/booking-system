using Domain.Enums;
using Domain.Models;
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
            if (string.IsNullOrWhiteSpace(tour.Name))
            {
                throw new NotFoundException("Tour name cannot be empty");
            }
            if (string.IsNullOrWhiteSpace(tour.Destination))
            {
                throw new NotFoundException("Destination cannot be empty");
            }
            if (tour.Capacity <= 0)
            {
                throw new NotFoundException("Capacity must be greater than zero");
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
            var tour = GetById(id);
            if (_bookingRepo.GetBookingsByTourId(id).Any())
            {
                throw new ValidationException("Cannot delete a tour with bookings");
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
    }
}
