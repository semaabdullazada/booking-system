using Domain.Models;

namespace Service.Interfaces.IRepositories
{
    public interface IUserRepo
    {
        void Create(User user);
        User? GetByEmail(string email);
        User? GetById(int id);
    }
}
