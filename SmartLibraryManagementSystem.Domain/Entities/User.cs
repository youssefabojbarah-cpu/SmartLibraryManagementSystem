using Domain.Enums;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }
        public UserRole Role { get; private set; }

        public User(string name, string email, string phoneNumber, UserRole role)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length < 10 || !phoneNumber.All(char.IsDigit))
                throw new ArgumentException("Invalid phone number");

            if (role != UserRole.Admin && role != UserRole.Member)
                throw new ArgumentException("Invalid role");
            
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            Role = role;

        }

        public User(int id, string name, string email, string phoneNumber, UserRole role)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id),
                "Id Cannot Not Be Less Than Or Uqual Zero");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be empty");

            if (string.IsNullOrWhiteSpace(phoneNumber) || phoneNumber.Length < 10 || !phoneNumber.All(char.IsDigit))
                throw new ArgumentException("Invalid phone number");

            if (role != UserRole.Admin && role != UserRole.Member)
                throw new ArgumentException("Invalid role");
            
            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
            Role = role;

        }
    }
}