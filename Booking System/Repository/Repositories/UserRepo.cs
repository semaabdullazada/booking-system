using Domain.Models;
using Repository.Data;
using Service.Interfaces.IRepositories;

namespace Repository.Repositories
{
    public class UserRepo : IUserRepo
    {
        private readonly AppDbContext _context;
        public UserRepo(AppDbContext context)
        {
            _context = context;
        }
        public void Create(User user)
        {
            _context.User.Add(user);
            _context.SaveChanges();
        }

        public User? GetByEmail(string email)
        {
            return _context.User.FirstOrDefault(u => u.Email == email);
        }

        public User? GetById(int id)
        {
            return _context.User.FirstOrDefault(u => u.Id == id);
        }
    }
}
