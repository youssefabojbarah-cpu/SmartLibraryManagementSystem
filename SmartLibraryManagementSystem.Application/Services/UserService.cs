using Application.Interfaces;
using Domain.Entities;
namespace Application.Services;
public class UserService
{

    private readonly IUserRepository _userRepository;


    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }


    public User GetUserById(int id)
    {
        User? user = _userRepository.GetById(id);

        if (user is null)
            throw new InvalidOperationException("User not found.");

        return user;
    }


    public void AddUser(User user)
    {
        if (_userRepository.GetByEmail(user.Email) is not null)
            throw new InvalidOperationException("Email already exists.");

        _userRepository.Add(user);
    }

    
    public void RemoveUser(int id)
    {
        _userRepository.Remove(id);
    }


    public IReadOnlyCollection<User> GetAllUsers() => _userRepository.GetAll();


    public User GetUserByEmail(string email)
    {
        User? user = _userRepository.GetByEmail(email);

        if (user is null)
            throw new InvalidOperationException("User not found.");

        return user;
    }

}

