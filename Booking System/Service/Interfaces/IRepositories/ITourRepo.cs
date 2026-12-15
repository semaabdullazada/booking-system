using Domain.Models;
namespace Service.Interfaces.IRepositories
{
    public interface ITourRepo
    {
        void Create(Tour tour);
        List<Tour> GetAll();
        Tour? GetById(int id);
        void Update(Tour tour);
        void Delete(int id);
        List<Tour> Search(string keyword);
        List<Tour> FilterByDestination(string destination);

    }
}
