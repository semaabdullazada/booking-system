using Domain.Models;

namespace Service.Interfaces.IRepositories
{
    public interface IUserRepo
    {
        void Create(User user);
        User? GetById(string email);
    }
}
