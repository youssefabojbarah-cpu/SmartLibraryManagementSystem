using Application.Services;
using Domain.Entities;
using Presentation.UI;

namespace Presentation.Menus
{
    public class BorrowMenu
    {
        private readonly BorrowService _borrowService;
        private readonly UserService _userService;
        private readonly BookService _bookService;

        public BorrowMenu(
            BorrowService borrowService,
            UserService userService,
            BookService bookService)
        {
            _borrowService = borrowService;
            _userService = userService;
            _bookService = bookService;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleUI.ShowHeader();

                ConsoleUI.ShowOption("1", "Borrow Book");
                ConsoleUI.ShowOption("2", "Return Book");
                ConsoleUI.ShowOption("3", "View All Borrow Records");
                ConsoleUI.ShowOption("4", "View Active Borrow Records");
                ConsoleUI.ShowOption("0", "Back");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select Option > ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        BorrowBook();
                        break;

                    case "2":
                        ReturnBook();
                        break;

                    case "3":
                        ViewAllBorrowRecords();
                        break;

                    case "4":
                        ViewActiveBorrowRecords();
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

        private void BorrowBook()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("User Id: ");

                if (!int.TryParse(Console.ReadLine(), out int userId))
                    throw new InvalidOperationException("Invalid user id.");

                User? user =
                    _userService.FindUserById(userId);

                if (user is null)
                    throw new InvalidOperationException(
                        "User not found.");

                Console.Write("Book Id: ");

                if (!int.TryParse(Console.ReadLine(), out int bookId))
                    throw new InvalidOperationException("Invalid book id.");

                Book? book =
                    _bookService.FindBookById(bookId);

                if (book is null)
                    throw new InvalidOperationException(
                        "Book not found.");

                BorrowRecord borrowRecord =
                    new BorrowRecord(user, book);

                _borrowService.AddBorrowRecord(
                    borrowRecord);

                ConsoleUI.ShowSuccess(
                    "Book borrowed successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void ReturnBook()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Borrow Record Id: ");

                if (!int.TryParse(
                    Console.ReadLine(),
                    out int borrowRecordId))
                {
                    throw new InvalidOperationException(
                        "Invalid borrow record id.");
                }

                _borrowService.ReturnBook(
                    borrowRecordId);

                ConsoleUI.ShowSuccess(
                    "Book returned successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void ViewAllBorrowRecords()
        {
            ConsoleUI.ShowHeader();

            IReadOnlyCollection<BorrowRecord> records =
                _borrowService.GetAllBorrowRecords();

            if (records.Count == 0)
            {
                ConsoleUI.ShowError(
                    "No borrow records found.");
            }
            else
            {
                foreach (BorrowRecord record in records)
                {
                    Console.WriteLine(
                        $"Id: {record.Id} | " +
                        $"User: {record.User.Name} | " +
                        $"Book: {record.Book.Title} | " +
                        $"Borrow Date: {record.BorrowDate} | " +
                        $"Return Date: {record.ReturnDate}");
                }
            }

            ConsoleUI.Pause();
        }

        private void ViewActiveBorrowRecords()
        {
            ConsoleUI.ShowHeader();

            IReadOnlyCollection<BorrowRecord> records =
                _borrowService.GetActiveBorrowRecords();

            if (records.Count == 0)
            {
                ConsoleUI.ShowError(
                    "No active borrow records found.");
            }
            else
            {
                foreach (BorrowRecord record in records)
                {
                    Console.WriteLine(
                        $"Id: {record.Id} | " +
                        $"User: {record.User.Name} | " +
                        $"Book: {record.Book.Title} | " +
                        $"Borrow Date: {record.BorrowDate}");
                }
            }

            ConsoleUI.Pause();
        }
    }

}
