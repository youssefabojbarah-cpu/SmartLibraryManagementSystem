using Application.Interfaces;
using Domain.Entities;
namespace Application.Services;

public class CategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
    }


    public Category GetCategoryById(int id)
    {
        Category? category = _categoryRepository.GetById(id);

        if(category is null)
            throw new InvalidOperationException("Category not found.");

        return category;
    }

    public void AddCategory(Category category)
    {
        if (_categoryRepository.GetByName(category.Name) is not null)
            throw new InvalidOperationException("Category already exists.");

        _categoryRepository.Add(category);
    }

    
    public IReadOnlyCollection<Category> GetAllCategories() => _categoryRepository.GetAll();


    public Category GetCategoryByName(string name)
    {
        Category? category = _categoryRepository.GetByName(name);

        if(category is null)
            throw new InvalidOperationException("Category not found.");

        return category;
    }


    public void RemoveCategory(int id)
    {
        _categoryRepository.Remove(id);
    }
}
