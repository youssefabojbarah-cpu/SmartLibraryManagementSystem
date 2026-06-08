using Domain.Entities;
namespace Application.Interfaces
{
    public interface ICategoryRepository
    {
        void Add(Category category);

        void Remove(Category category);

        void Update(Category category);

        Category? GetById(int id);

        Category? GetByName(string name);

        IReadOnlyCollection<Category> GetAll();
    }
}