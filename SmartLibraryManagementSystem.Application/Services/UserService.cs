using Domain.Entities;
using Domain.Enums;
namespace Application.Services
{
    public class UserService
    {
        private int _nextId = 0;

        private readonly List<User> _users;

        public UserService()
        {
            _users = new List<User>();
        }

        private int GetNextId() => ++_nextId;

        public User? FindUserById(int id)
        {
            foreach (var user in _users)
            {
                if (user.Id == id)
                    return user;
            }

            return null;
        }

        private User GetUserOrThrow(int id)
        {
            User? user = FindUserById(id);

            if (user is null)
                throw new InvalidOperationException("User not found.");

            return user;
        }

        public void AddUser(User user)
        {
            if (user is null)
                throw new ArgumentNullException(nameof(user));

            foreach (User u in _users)
            {
                if (user.Email.ToLower() == u.Email.ToLower())
                    throw new InvalidOperationException("A User with the same email already exists.");
            }

            user.SetId(GetNextId());
            _users.Add(user);
        }
        
        public void RemoveUser(int id)
        {
            User user = GetUserOrThrow(id);

            _users.Remove(user);
        }

        public void ChangeName(int id, string name)
        {
            User user = GetUserOrThrow(id);

            user.ChangeName(name);
        }

        public void ChangeEmail(int id, string email)
        {
            User user = GetUserOrThrow(id);

            foreach (User u in _users)
            {
                if (u.Email.ToLower() == email.ToLower())
                    throw new InvalidOperationException("A User with the same email already exists.");
            }

            user.ChangeEmail(email);
        }
        
        public void ChangeRole(int id, UserRole role)
        {
            User user = GetUserOrThrow(id);

            user.ChangeRole(role);
        }

        public IReadOnlyCollection<User> GetAllUsers() => _users;

        public User? SearchByEmail(string email)
        {
            foreach (var user in _users)
            {
                if (user.Email.ToLower() == email.ToLower())
                    return user;
            }

            return null;
        }

        public IReadOnlyCollection<User> SearchByName(string name)
        {
            List<User> users = new List<User>();

            foreach (var user in _users)
            {
                if (user.Name.ToLower() == name.ToLower())
                    users.Add(user);
            }

            return users;
        }
    }
}
