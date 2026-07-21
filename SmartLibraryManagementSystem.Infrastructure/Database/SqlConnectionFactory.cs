using Microsoft.Data.SqlClient;
namespace Infrastructure.Database;
public class SqlConnectionFactory
{
    readonly string _connectionString;

    public SqlConnectionFactory(string connectionString)
    {
        
        _connectionString = connectionString;
    }

    public SqlConnection CreateConnection()
    {
        SqlConnection connection = new SqlConnection(_connectionString);

        return connection;
    }

}