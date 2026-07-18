using Domain.Entities;
namespace Application.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);

        void Remove(int userId);

        User? GetById(int id);

        User? GetByEmail(string email);

        IReadOnlyCollection<User> GetAll();

    }
}