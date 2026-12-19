using Domain.Models;
using Repository.Data;
using Service.Helpers.Constants;
using Service.Interfaces.IRepositories;
namespace Repository.Repositories
{
    public class TourRepo : ITourRepo
    {
        private readonly AppDbContext _context;
        public TourRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Create(Tour tour)
        {
            _context.Tour.Add(tour);
            _context.SaveChanges();

        }

        public void Delete(int id)
        {
            var tour = GetById(id);
            if (tour != null) 
            {
                _context.Tour.Remove(tour);
                _context.SaveChanges();
            }
        }

        public List<Tour> FilterByDestination(string destination)
        {
           return _context.Tour.Where(d=>d.Destination == destination).ToList();
        }

        public List<Tour> GetAll()
        {
            return _context.Tour.ToList();
        }

        public Tour? GetById(int id)
        {
            return _context.Tour.Find(id);
        }

        public List<Tour> Search(string keyword)
        {
            return _context.Tour.Where(t => t.Name.Contains(keyword) || t.Destination.Contains(keyword)).ToList();
        }

        public void Update(Tour tour)
        {
            _context.Tour.Update(tour);
            _context.SaveChanges();
        }
    }
}
