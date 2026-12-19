using Domain.Enums;
using Domain.Models;

namespace Service.Services.IServices
{
    public interface ITourService
    {
        void Create(Tour tour);

        List<Tour> GetAll();
        Tour GetById(int id);
        void Update(Tour tour);
        void Delete(int id);
        List<Tour> Search(string keyword);
        int GetAvailableSeats(int TourId);
        List<Tour> FilterByDestination(string destination);
        List<Tour> GetMostBookedTours(int topCount);

        List<Tour> FilterTours(
            string? destination,
            decimal? minPrice,
            decimal? maxPrice,
            DateTime? startDate,
            DateTime? endDate,
            SortDirection sortDirection

            );
 
    }
}
