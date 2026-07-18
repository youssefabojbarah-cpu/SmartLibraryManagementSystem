using Application.Interfaces;
using Domain.Entities;
namespace Application.Services
{
    public class CategoryService
    {
        private readonly ICategoryRepository _CategoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _CategoryRepository = categoryRepository;
        }

        public Category? FindCategoryById(int id)
        {
            return _CategoryRepository.GetById(id);
        }

        private Category GetCategoryOrThrow(int id)
        {
            Category? category = FindCategoryById(id);

            if (category is null)
                throw new InvalidOperationException("Category not found");
            
            return category;
        }

        public void RemoveCategory(int id)
        {
            _CategoryRepository.Remove(id);
        }

        public IReadOnlyCollection<Category> GetAllCategories()
        {
            return _CategoryRepository.GetAll();
        }

        public  IReadOnlyCollection<Category> SearchByName(string name)
        {
            List<Category> categories = new List<Category>();

            foreach (var category in _CategoryRepository.GetAll())
            {
                if (category.Name.ToLower() == name.ToLower())
                    categories.Add(category);
            }

            return categories;
        }
    }
}
