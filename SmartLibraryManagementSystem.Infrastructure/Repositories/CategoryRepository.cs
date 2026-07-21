using Microsoft.Data.SqlClient;
using Infrastructure.Database;
using Application.Interfaces;
using Domain.Entities;
using System.Data;

namespace Infrastructure.Repositories;

public class CategoryRepository : ICategoryRepository
{
    readonly SqlConnectionFactory _connectionFactory;

    public CategoryRepository(SqlConnectionFactory sqlConnectionFactory)
    {
        _connectionFactory = sqlConnectionFactory;
    }


    public void Add(Category category)
    {
        if (category is null)
            throw new ArgumentNullException(nameof(category),
            "Can Not Add Null Category");

        string sql = @"
            INSERT INTO Categories
            (Name, Description)
            VALUES (@Name, @Description);";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = category.Name;

        if (category.Description ==  null)
        {
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = DBNull.Value;
        }
        else
        {
            command.Parameters.Add("@Description", SqlDbType.NVarChar, 500).Value = category.Description;
        }

        command.ExecuteNonQuery();
    }


    public void Remove(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        string sql = @"
            DELETE FROM Categories
            WHERE CategoryId = @CategoryId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = id;

        command.ExecuteNonQuery();
    }


    public IReadOnlyCollection<Category> GetAll()
    {
        List<Category> categories = new List<Category>();

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        string sql = @"
            SELECT
                CategoryId,
                Name,
                Description
            FROM Categories";

        SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        int ixId = reader.GetOrdinal("CategoryId");
        int ixName = reader.GetOrdinal("Name");
        int ixDescription = reader.GetOrdinal("Description");

        while (reader.Read())
        {
            categories.Add(MapCategory(reader, ixId, ixName, ixDescription));
        }

        return categories;
    }


    public Category? GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        string sql = @"
            SELECT 
                CategoryId,
                Name, 
                Description
            FROM Categories
            WHERE CategoryId = @CategoryId;";

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = id;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("CategoryId");
        int ixName = reader.GetOrdinal("Name");
        int ixDescription = reader.GetOrdinal("Description");

        Category category = MapCategory(reader, ixId, ixName, ixDescription);

        return category;
    }


    public Category? GetByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentNullException(nameof(name), "Name Can Not Be Null");
        
        string sql = @"
            SELECT
                CategoryId,
                Name,
                Description
            FROM Categories
            WHERE Name = @Name;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Name", SqlDbType.NVarChar, 150).Value = name;

        using SqlDataReader reader = command.ExecuteReader();

        if(!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("CategoryId");
        int ixName = reader.GetOrdinal("Name");
        int ixDescription = reader.GetOrdinal("Description");


        Category category =  MapCategory(reader, ixId, ixName, ixDescription);

        return category;

    }


    private static Category MapCategory(SqlDataReader reader, int ixId, int ixName, int ixDescription)
    {

        int id = reader.GetInt32(ixId);

        string name = reader.GetString(ixName);

        string? description =
        reader.IsDBNull(ixDescription)
        ? null
        : reader.GetString(ixDescription);

        return new Category(id, name, description);
    }
    
}