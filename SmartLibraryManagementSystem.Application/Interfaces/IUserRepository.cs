using Domain.Entities;
namespace Application.Interfaces
{
    public interface IUserRepository
    {
        void Add(User user);

        void Remove(User user);

        void Update(User user);

        User? GetById(int id);

        User? GetByEmail(string email);

        IReadOnlyCollection<User> GetAll();

    }
}