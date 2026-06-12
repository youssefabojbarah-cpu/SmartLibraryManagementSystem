using Application.Services;
using Domain.Entities;
using Presentation.UI;

namespace Presentation.Menus
{
    public class CategoryMenu
    {
        private readonly CategoryService _categoryService;

        public CategoryMenu(CategoryService categoryService)
        {
            _categoryService = categoryService;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleUI.ShowHeader();

                ConsoleUI.ShowOption("1", "Add Category");
                ConsoleUI.ShowOption("2", "Remove Category");
                ConsoleUI.ShowOption("3", "View All Categories");
                ConsoleUI.ShowOption("4", "Search By Name");
                ConsoleUI.ShowOption("0", "Back");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select Option > ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCategory();
                        break;

                    case "2":
                        RemoveCategory();
                        break;

                    case "3":
                        ViewAllCategories();
                        break;

                    case "4":
                        SearchByName();
                        break;

                    case "0":
                        return;

                    default:
                        ConsoleUI.ShowError("Invalid option.");
                        ConsoleUI.Pause();
                        break;
                }
            }
        }

        private void AddCategory()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Category Name: ");

                string name =
                    Console.ReadLine() ?? string.Empty;

                Category category =
                    new Category(name);

                _categoryService.AddCategory(category);

                ConsoleUI.ShowSuccess(
                    "Category added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void RemoveCategory()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Category Id: ");

                if (!int.TryParse(
                    Console.ReadLine(),
                    out int categoryId))
                {
                    throw new InvalidOperationException(
                        "Invalid category id.");
                }

                _categoryService.RemoveCategory(categoryId);

                ConsoleUI.ShowSuccess(
                    "Category removed successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void ViewAllCategories()
        {
            ConsoleUI.ShowHeader();

            IReadOnlyCollection<Category> categories =
                _categoryService.GetAllCategories();

            if (categories.Count == 0)
            {
                ConsoleUI.ShowError(
                    "No categories found.");
            }
            else
            {
                foreach (Category category in categories)
                {
                    Console.WriteLine(
                        $"Id: {category.Id} | " +
                        $"Name: {category.Name}");
                }
            }

            ConsoleUI.Pause();
        }

        private void SearchByName()
        {
            ConsoleUI.ShowHeader();

            Console.Write("Category Name: ");

            string name =
                Console.ReadLine() ?? string.Empty;

            IReadOnlyCollection<Category> categories =
                _categoryService.SearchByName(name);

            if (categories.Count == 0)
            {
                ConsoleUI.ShowError(
                    "No categories found.");
            }
            else
            {
                foreach (Category category in categories)
                {
                    Console.WriteLine(
                        $"Id: {category.Id}");
                    Console.WriteLine(
                        $"Name: {category.Name}");
                    Console.WriteLine();
                }
            }

            ConsoleUI.Pause();
        }
    }

}
