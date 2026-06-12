using Application.Services;
using Domain.Entities;
using Domain.Enums;
using Presentation.UI;

namespace Presentation.Menus
{
    public class UserMenu
    {
        private readonly UserService _userService;

        public UserMenu(UserService userService)
        {
            _userService = userService;
        }

        public void Run()
        {
            while (true)
            {
                ConsoleUI.ShowHeader();

                ConsoleUI.ShowOption("1", "Add User");
                ConsoleUI.ShowOption("2", "Remove User");
                ConsoleUI.ShowOption("3", "View All Users");
                ConsoleUI.ShowOption("4", "Search By Email");
                ConsoleUI.ShowOption("0", "Back");

                Console.WriteLine();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.Write("Select Option > ");
                Console.ResetColor();

                string? choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddUser();
                        break;

                    case "2":
                        RemoveUser();
                        break;

                    case "3":
                        ViewAllUsers();
                        break;

                    case "4":
                        SearchByEmail();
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

        private void AddUser()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Name: ");
                string name = Console.ReadLine() ?? string.Empty;

                Console.Write("Email: ");
                string email = Console.ReadLine() ?? string.Empty;

                Console.Write("Phone Number: ");
                string phoneNumber = Console.ReadLine() ?? string.Empty;

                Console.WriteLine();
                Console.WriteLine("Available Roles:");
                Console.WriteLine("► [1] Admin");
                Console.WriteLine("► [2] Member");

                Console.Write("Role: ");

                if (!int.TryParse(Console.ReadLine(), out int roleChoice))
                    throw new InvalidOperationException("Invalid role.");
                
                UserRole role;

                switch (roleChoice)
                {
                    case 1:
                        role = UserRole.Admin;
                        break;

                    case 2:
                        role = UserRole.Member;
                        break;

                    default:
                        throw new InvalidOperationException("Invalid role.");
                }

                User user = new User(
                    name,
                    email,
                    phoneNumber,
                    role);

                _userService.AddUser(user);

                ConsoleUI.ShowSuccess(
                    "User added successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void RemoveUser()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("User Id: ");

                if (!int.TryParse(Console.ReadLine(), out int userId))
                    throw new InvalidOperationException("Invalid user id.");

                _userService.RemoveUser(userId);

                ConsoleUI.ShowSuccess(
                    "User removed successfully.");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }

        private void ViewAllUsers()
        {
            ConsoleUI.ShowHeader();

            IReadOnlyCollection<User> users =
                _userService.GetAllUsers();

            if (users.Count == 0)
            {
                ConsoleUI.ShowError("No users found.");
            }
            else
            {
                foreach (User user in users)
                {
                    Console.WriteLine(
                        $"Id: {user.Id} | " +
                        $"Name: {user.Name} | " +
                        $"Email: {user.Email} | " +
                        $"Phone: {user.PhoneNumber} | " +
                        $"Role: {user.Role}");
                }
            }

            ConsoleUI.Pause();
        }

        private void SearchByEmail()
        {
            try
            {
                ConsoleUI.ShowHeader();

                Console.Write("Email: ");

                string email =
                    Console.ReadLine() ?? string.Empty;

                User? user =
                    _userService.SearchByEmail(email);

                if (user is null)
                    throw new InvalidOperationException(
                        "User not found.");

                Console.WriteLine();

                Console.WriteLine($"Id: {user.Id}");
                Console.WriteLine($"Name: {user.Name}");
                Console.WriteLine($"Email: {user.Email}");
                Console.WriteLine($"Phone: {user.PhoneNumber}");
                Console.WriteLine($"Role: {user.Role}");
            }
            catch (Exception ex)
            {
                ConsoleUI.ShowError(ex.Message);
            }

            ConsoleUI.Pause();
        }
    }
}
