using Application.Services;
using Domain.Entities;
using Presentation.UI;

namespace Presentation.Menus
{
    public class BookMenu
    {
        private readonly BookService _bookService;
        private readonly CategoryService _categoryService;

        public BookMenu(
            BookService bookService,
            CategoryService categoryService)
        {
            _bookService = bookService;
            _categoryService = categoryService;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleUI.ShowHeader();

                ConsoleUI.ShowOption("1", "Add Book");
                ConsoleUI.ShowOption("2", "Remove Book");
                ConsoleUI.ShowOption("3", "View All Books");
                ConsoleUI.ShowOption("4", "Search By Title");
                ConsoleUI.ShowOption("0", "Back");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select Option > ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddBook();
                        break;

                    case "2":
                        RemoveBook();
                        break;

                    case "3":
                        ViewAllBooks();
                        break;

                    case "4":
                        SearchByTitle();
                        break;

                    case "0":
                        return;

                    default:
                        ConsoleUI.ShowError("Invalid option.");
                        Console.ReadKey();
                        break;
                }
            }
        }

        private void AddBook()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Title: ");
                string title = Console.ReadLine() ?? string.Empty;

                Console.Write("Author: ");
                string author = Console.ReadLine() ?? string.Empty;

                Console.Write("ISBN: ");
                string isbn = Console.ReadLine() ?? string.Empty;

                Console.Write("Published Year: ");

                if (!int.TryParse(Console.ReadLine(), out int publishedYear))
                    throw new InvalidOperationException("Invalid year.");

                Console.Write("Quantity: ");

                if (!int.TryParse(Console.ReadLine(), out int quantity))
                    throw new InvalidOperationException("Invalid quantity.");

                Console.WriteLine();
                Console.WriteLine("Available Categories:");

                foreach (Category category in _categoryService.GetAllCategories())
                {
                    Console.WriteLine(
                        $"[{category.Id}] {category.Name}");
                }

                Console.WriteLine();
                Console.Write("Category Id: ");

                if (!int.TryParse(Console.ReadLine(), out int categoryId))
                    throw new InvalidOperationException("Invalid category id.");

                Category? categoryToUse =
                    _categoryService.FindCategoryById(categoryId);

                if (categoryToUse is null)
                    throw new InvalidOperationException(
                        "Category not found.");

                Book book = new Book(
                    title,
                    author,
                    isbn,
                    categoryToUse,
                    quantity,
                    publishedYear);

                _bookService.AddBook(book);

                ConsoleUI.ShowSuccess(
                    "Book added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void RemoveBook()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Book Id: ");

                if (!int.TryParse(Console.ReadLine(), out int bookId))
                    throw new InvalidOperationException("Invalid book id.");

                _bookService.RemoveBook(bookId);

                ConsoleUI.ShowSuccess("Book removed successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void ViewAllBooks()
        {
            ConsoleUI.ShowHeader();

            IReadOnlyCollection<Book> books =
                _bookService.GetAllBooks();

            if (books.Count == 0)
            {
                ConsoleUI.ShowError("No books found.");
            }
            else
            {
                foreach (Book book in books)
                {
                    Console.WriteLine(
                        $"Id: {book.Id} | " +
                        $"Title: {book.Title} | " +
                        $"Author: {book.Author} | " +
                        $"ISBN: {book.ISBN} | " +
                        $"Category: {book.Category.Name} | " +
                        $"Year: {book.PublishedYear} | " +
                        $"Quantity: {book.Quantity}");
                }
            }

            ConsoleUI.Pause();
        }

        private void SearchByTitle()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Title: ");

                string title =
                    Console.ReadLine() ?? string.Empty;

                Book? book =
                    _bookService.SearchByTitle(title);

                if (book is null)
                    throw new InvalidOperationException(
                        "Book not found.");

                Console.WriteLine();

                Console.WriteLine(
                    $"Id: {book.Id}");

                Console.WriteLine(
                    $"Title: {book.Title}");

                Console.WriteLine(
                    $"Author: {book.Author}");

                Console.WriteLine(
                    $"ISBN: {book.ISBN}");

                Console.WriteLine(
                    $"Category: {book.Category.Name}");

                Console.WriteLine(
                    $"Published Year: {book.PublishedYear}");

                Console.WriteLine(
                    $"Quantity: {book.Quantity}");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }
    }
}