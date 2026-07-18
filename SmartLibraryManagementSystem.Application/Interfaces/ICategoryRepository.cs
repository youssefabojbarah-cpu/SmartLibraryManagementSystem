using Domain.Entities;
namespace Application.Interfaces
{
    public interface ICategoryRepository
    {
        void Add(Category category);

        void Remove(int categoryId);

        Category? GetById(int id);

        Category? GetByName(string name);

        IReadOnlyCollection<Category> GetAll();
    }
}