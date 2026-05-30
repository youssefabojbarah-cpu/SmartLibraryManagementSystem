using Domain.Entities;
namespace Application.Services
{
    public class CategoryService
    {
        private int _nextId = 0;
        private readonly List<Category> _categories;

        public CategoryService()
        {
            _categories = new List<Category>();
        }

        private int GetNextId() => ++_nextId;
        public Category? FindCategoryById(int id)
        {
            foreach (var category in _categories)
            {
                if (category.Id == id)
                    return category;
            }
            return null;
        }

        private Category GetCategoryOrThrow(int id)
        {
            Category? category = FindCategoryById(id);

            if (category is null)
                throw new InvalidOperationException("Category not found");
            
            return category;
        }

        public void AddCategory(Category category)
        {
            if (category is null)
                throw new ArgumentNullException(nameof(category));

            foreach (Category c in _categories)
            {
                if (category.Name.ToLower() == c.Name.ToLower())
                    throw new InvalidOperationException("A category with the same name already exists.");
            }

            category.SetId(GetNextId());

            _categories.Add(category);
        }

        public void RemoveCategory(int id)
        {
            Category category = GetCategoryOrThrow(id);

            _categories.Remove(category);
        }

        public IReadOnlyCollection<Category> GetAllCategories()
        {
            return _categories;
        }

        public  IReadOnlyCollection<Category> SearchByName(string name)
        {
            List<Category> categories = new List<Category>();

            foreach (var category in _categories)
            {
                if (category.Name.ToLower() == name.ToLower())
                    categories.Add(category);
            }

            return categories;
        }
    }
}
