using Microsoft.Data.SqlClient;
using Infrastructure.Database;
using Application.Interfaces;
using Domain.Entities;
using System.Data;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    readonly SqlConnectionFactory _connectionFactory;

    public UserRepository(SqlConnectionFactory sqlConnectionFactory)
    {
        _connectionFactory = sqlConnectionFactory;
    }


    public void Add(User user)
    {
        if (user is null)
            throw new ArgumentNullException(nameof(user));
        
        string sql = @"
            INSERT INTO Users
            (Name, PhoneNumber, Email, Role)
            VALUES (@Name, @PhoneNumber, @Email, @Role);";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = user.Name;
        command.Parameters.Add("@PhoneNumber", SqlDbType.NVarChar, 20).Value = user.PhoneNumber;
        command.Parameters.Add("@Email", SqlDbType.NVarChar, 250).Value = user.Email;
        command.Parameters.Add("@Role", SqlDbType.TinyInt).Value = (byte)user.Role;

        command.ExecuteNonQuery();
    }


    public void Remove(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        string sql = @"
            DELETE FROM Users
            WHERE UserId = @UserId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

        command.ExecuteNonQuery();
    }


    public IReadOnlyCollection<User> GetAll()
    {
        List<User> users = new List<User>();

        string sql = @"
            SELECT 
                UserId,
                Name,
                PhoneNumber,
                Email,
                Role
            FROM Users;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        int ixId = reader.GetOrdinal("UserId");
        int ixName = reader.GetOrdinal("Name");
        int ixPhone = reader.GetOrdinal("PhoneNumber");
        int ixEmail = reader.GetOrdinal("Email");
        int ixRole = reader.GetOrdinal("Role");

        while (reader.Read())
        {
            users.Add(MapUser(reader, ixId, ixName, ixPhone, ixEmail, ixRole));
        }

        return users;
    }


    public User? GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        string sql = @"
            SELECT 
                UserId,
                Name,
                PhoneNumber,
                Email,
                Role
            FROM Users
            WHERE UserId = @UserId;";

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@UserId", SqlDbType.Int).Value = id;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("UserId");
        int ixName = reader.GetOrdinal("Name");
        int ixPhone = reader.GetOrdinal("PhoneNumber");
        int ixEmail = reader.GetOrdinal("Email");
        int ixRole = reader.GetOrdinal("Role");

        User user = MapUser(reader, ixId, ixName, ixPhone, ixEmail, ixRole);

        return user;
    }


    public User? GetByEmail(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentNullException(nameof(email), "Email cannot be null");

        string sql = @"
            SELECT 
                UserId,
                Name,
                PhoneNumber,
                Email,
                Role
            FROM Users
            WHERE Email = @Email;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Email", SqlDbType.NVarChar, 250).Value = email;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("UserId");
        int ixName = reader.GetOrdinal("Name");
        int ixPhone = reader.GetOrdinal("PhoneNumber");
        int ixEmail = reader.GetOrdinal("Email");
        int ixRole = reader.GetOrdinal("Role");

        User user = MapUser(reader, ixId, ixName, ixPhone, ixEmail, ixRole);

        return user;
    }


    private static User MapUser(SqlDataReader reader, int ixId, int ixName, int ixPhone, int ixEmail, int ixRole)
    {
        int id = reader.GetInt32(ixId);
        string name = reader.GetString(ixName);
        string phoneNumber = reader.GetString(ixPhone);
        string email = reader.GetString(ixEmail);
        byte role = reader.GetByte(ixRole);

        return new User(
            id, 
            name, 
            phoneNumber, 
            email, 
            (Domain.Enums.UserRole)role);
    }
}