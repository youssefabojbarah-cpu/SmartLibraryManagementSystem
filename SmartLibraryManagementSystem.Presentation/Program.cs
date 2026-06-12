using Application.Services;
using Application.Interfaces;
using Infrastructure.Repositories;
using Presentation.Menus;

namespace Presentation.Program
{
    public class Program
    {
        public static void Main(string[] args)
        {
            IBookRepository bookRepository =
                new JsonBookRepository();

            IUserRepository userRepository =
                new JsonUserRepository();

            ICategoryRepository categoryRepository =
                new JsonCategoryRepository();

            IBorrowRepository borrowRepository =
                new JsonBorrowRepository(
                    userRepository,
                    bookRepository);

            BookService bookService =
                new BookService(bookRepository);

            UserService userService =
                new UserService(userRepository);

            CategoryService categoryService =
                new CategoryService(categoryRepository);

            BorrowService borrowService =
                new BorrowService(borrowRepository);

            BookMenu bookMenu =
                new BookMenu(bookService, categoryService);

            UserMenu userMenu =
                new UserMenu(userService);

            CategoryMenu categoryMenu =
                new CategoryMenu(categoryService);

            BorrowMenu borrowMenu =
                new BorrowMenu(borrowService, userService, bookService);

            MainMenu mainMenu =
                new MainMenu(
                    bookMenu,
                    userMenu,
                    categoryMenu,
                    borrowMenu);

            mainMenu.Run();
        }
    }
}