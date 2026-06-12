using Domain.Entities;
using Application.Interfaces;
using System.Text.Json;

namespace Infrastructure.Repositories
{
    public class JsonCategoryRepository : ICategoryRepository
    {
        private const string FilePath = "Data/category.json";
        private readonly List<Category> _categories;

        public JsonCategoryRepository()
        {
            _categories = LoadCategories();
        }

        private int GetNextId()
        {
            int maxId = 0;

            if (_categories.Count == 0)
                return 1;

            foreach (Category category in _categories)
            {
                if (maxId < category.Id)
                    maxId = category.Id;
            }

            return maxId + 1;
        }

        private List<Category> LoadCategories()
        {
            if (!File.Exists(FilePath))
                return new List<Category>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Category>();

            List<Category>? categories = 
                JsonSerializer.Deserialize<List<Category>>(json);

            return categories ?? new List<Category>();
        }

        private void SaveCategories()
        {
            string json = JsonSerializer.Serialize(
                _categories,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });
            
            File.WriteAllText(FilePath, json);
        }

        public void Add(Category category)
        {
            category.SetId(GetNextId());

            _categories.Add(category);

            SaveCategories();
        }

        public void Remove(Category category)
        {
            _categories.Remove(category);

            SaveCategories();
        }

        public void Update(Category category)
        {
            SaveCategories();
        }

        public Category? GetById(int id)
        {
            foreach (Category category in _categories)
            {
                if (category.Id == id)
                    return category;
            }

            return null;
        }

        public Category? GetByName(string name)
        {
            foreach (Category category in _categories)
            {
                if (category.Name.ToLower() == name.ToLower())
                    return category;
            }

            return null;
        }

        public IReadOnlyCollection<Category> GetAll()
        {
            return _categories.AsReadOnly();
        }


    }
}