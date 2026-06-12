using Domain.Entities;
using System.Text.Json;
using Application.Interfaces;
namespace Infrastructure.Repositories
{
    public class JsonUserRepository : IUserRepository
    {
        private const string FilePath = "Data/users.json";
        private readonly List<User> _users;

        public JsonUserRepository()
        {
            _users = LoadUsers();
        }

        private List<User> LoadUsers()
        {
            if (!File.Exists(FilePath))
                return new List<User> ();
            
            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<User>();

            List<User>? users = JsonSerializer.Deserialize<List<User>>(json);

            return users ?? new List<User>();
        }

        private void SaveUsers()
        {
            string json = JsonSerializer.Serialize(
                _users,
                new JsonSerializerOptions{
                    WriteIndented = true               
            });

            File.WriteAllText(FilePath, json);
        }

        private int GetNextId()
        {
            int maxId = 0;

            if (_users.Count == 0)
                return 1;

            foreach (User user in _users)
            {
                if (maxId < user.Id)
                    maxId = user.Id;
            }

            return maxId + 1;
        }

        public void Add(User user)
        {
            user.SetId(GetNextId());

            _users.Add(user);

            SaveUsers();
        }

        public void Remove(User user)
        {
            _users.Remove(user);

            SaveUsers();
        }

        public void Update(User user)
        {
            SaveUsers();
        }

        public User? GetById (int id)
        {
            foreach (User user in _users)
            {
                if (user.Id == id)
                    return user;
            }

            return null;
        }

        public User? GetByEmail(string email)
        {
            foreach (User user in _users)
            {
                if (user.Email.ToLower() == email.ToLower())
                    return user;
            }

            return null;
        }

        public IReadOnlyCollection<User> GetAll()
        {
            return _users.AsReadOnly();
        }
    }
}
