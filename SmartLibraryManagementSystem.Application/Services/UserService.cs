using Application.Interfaces;
using Domain.Entities;
using Domain.Enums;
namespace Application.Services
{
    public class UserService
    {

        private readonly IUserRepository _userRepository;

        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User? FindUserById(int id)
        {
            return _userRepository.GetById(id);
        }

        private User GetUserOrThrow(int id)
        {
            User? user = _userRepository.GetById(id);

            if (user is null)
                throw new InvalidOperationException("User not found.");

            return user;
        }

        public void AddUser(User user)
        {
            if (user is null)
                throw new ArgumentNullException(nameof(user));

            foreach (User u in _userRepository.GetAll())
            {
                if (_userRepository.GetByEmail(user.Email) is not null)
                    throw new InvalidOperationException(
                        "A User with the same email already exists.");
            }

            _userRepository.Add(user);
        }
        
        public void RemoveUser(int id)
        {
            User user = GetUserOrThrow(id);

            _userRepository.Remove(user);
        }

        public void ChangeName(int id, string name)
        {
            User user = GetUserOrThrow(id);

            user.ChangeName(name);

            _userRepository.Update(user);
        }

        public void ChangeEmail(int id, string email)
        {
            User user = GetUserOrThrow(id);

            foreach (User u in _userRepository.GetAll())
            {
                if (_userRepository.GetByEmail(email) is not null)
                    throw new InvalidOperationException(
                        "A User with the same email already exists.");
            }

            user.ChangeEmail(email);

            _userRepository.Update(user);
        }
        
        public void ChangeRole(int id, UserRole role)
        {
            User user = GetUserOrThrow(id);

            user.ChangeRole(role);

            _userRepository.Update(user);
        }

        public IReadOnlyCollection<User> GetAllUsers() => _userRepository.GetAll();

        public User? SearchByEmail(string email)
        {
            foreach (var user in _userRepository.GetAll())
            {
                if (user.Email.ToLower() == email.ToLower())
                    return user;
            }

            return null;
        }

        public IReadOnlyCollection<User> SearchByName(string name)
        {
            List<User> users = new List<User>();

            foreach (var user in _userRepository.GetAll())
            {
                if (user.Name.ToLower() == name.ToLower())
                    users.Add(user);
            }

            return users;
        }
    }
}
