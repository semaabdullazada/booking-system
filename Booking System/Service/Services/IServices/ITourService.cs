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
    }
}
