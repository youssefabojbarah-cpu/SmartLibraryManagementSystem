using Presentation.UI;

namespace Presentation.Menus
{
    public class MainMenu
    {
        private readonly BookMenu _bookMenu;
        private readonly UserMenu _userMenu;
        private readonly CategoryMenu _categoryMenu;
        private readonly BorrowMenu _borrowMenu;

        public MainMenu(
            BookMenu bookMenu,
            UserMenu userMenu,
            CategoryMenu categoryMenu,
            BorrowMenu borrowMenu)
        {
            _bookMenu = bookMenu;
            _userMenu = userMenu;
            _categoryMenu = categoryMenu;
            _borrowMenu = borrowMenu;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleUI.ShowHeader();

                ConsoleUI.ShowOption("1", "Books");
                ConsoleUI.ShowOption("2", "Users");
                ConsoleUI.ShowOption("3", "Categories");
                ConsoleUI.ShowOption("4", "Borrowing");
                ConsoleUI.ShowOption("0", "Exit");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select Option > ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        _bookMenu.Run();
                        break;

                    case "2":
                        _userMenu.Run();
                        break;

                    case "3":
                        _categoryMenu.Run();
                        break;

                    case "4":
                        _borrowMenu.Run();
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
    }
}