using Application.Services;
using Application.Interfaces;
using Infrastructure.Repositories;
using Infrastructure.Database;
using Presentation.Menus;
namespace Presentation;
public class Program
{
    public static void Main(string[] args)
    {
        string connectionString =
            "Server=.;Database=SmartLibraryDB;Trusted_Connection=True;TrustServerCertificate=True;";

        SqlConnectionFactory connectionFactory = new SqlConnectionFactory(connectionString);

        IBookRepository bookRepository =
            new BookRepository(connectionFactory);

        IUserRepository userRepository =
            new UserRepository(connectionFactory);

        ICategoryRepository categoryRepository =
            new CategoryRepository(connectionFactory);

        IBorrowRepository borrowRepository =
            new BorrowRepository(connectionFactory);

        BookService bookService =
            new BookService(bookRepository);

        UserService userService =
            new UserService(userRepository);

        CategoryService categoryService =
            new CategoryService(categoryRepository);

        BorrowService borrowService =
            new BorrowService(borrowRepository, bookRepository, userRepository);

        BookMenu bookMenu =
            new BookMenu(bookService, categoryService);

        UserMenu userMenu =
            new UserMenu(userService);

        CategoryMenu categoryMenu =
            new CategoryMenu(categoryService);

        BorrowMenu borrowMenu =
            new BorrowMenu(borrowService);

        MainMenu mainMenu =
            new MainMenu(
                bookMenu,
                userMenu,
                categoryMenu,
                borrowMenu);

        mainMenu.Run();
    }
}
