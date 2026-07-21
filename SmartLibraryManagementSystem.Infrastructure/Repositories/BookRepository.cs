using Microsoft.Data.SqlClient;
using Infrastructure.Database;
using Application.Interfaces;
using Domain.Entities;
using System.Data;

namespace Infrastructure.Repositories;

public class BookRepository : IBookRepository
{
    readonly SqlConnectionFactory _connectionFactory;

    public BookRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }


    public void Add(Book book)
    {
        if (book is null)
            throw new ArgumentNullException(nameof(book));

        string sql = @"
            INSERT INTO Books

            (Title,
            Author,
            ISBN,
            PublishedYear,
            Quantity,
            AvailableQuantity,
            CategoryId)

            VALUES(
            @Title,
            @Author,
            @ISBN,
            @PublishedYear,
            @Quantity,
            @AvailableQuantity,
            @CategoryId);";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@Title", SqlDbType.NVarChar, 100).Value = book.Title;
        command.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = book.Author;
        command.Parameters.Add("@ISBN", SqlDbType.NVarChar, 20).Value = book.ISBN;
        command.Parameters.Add("@PublishedYear", SqlDbType.Int).Value = book.PublishedYear;
        command.Parameters.Add("@Quantity", SqlDbType.Int).Value = book.Quantity;
        command.Parameters.Add("@AvailableQuantity", SqlDbType.Int).Value = book.AvailableQuantity;
        command.Parameters.Add("@CategoryId", SqlDbType.Int).Value = book.CategoryId;

        command.ExecuteNonQuery();

    }


    public void Remove(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        string sql = @"
            DELETE FROM Books
            WHERE BookId = @BookId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@BookId", SqlDbType.Int).Value = id;

        command.ExecuteNonQuery();
    }


    public IReadOnlyCollection<Book> GetAll()
    {
        List<Book> books = new List<Book>();

        string sql = @"
            SELECT
                BookId,
                Title,
                Author,
                ISBN,
                PublishedYear,
                Quantity,
                AvailableQuantity,
                CategoryId
            FROM Books;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        int ixId = reader.GetOrdinal("BookId");
        int ixTitle = reader.GetOrdinal("Title");
        int ixAuthor = reader.GetOrdinal("Author");
        int ixISBN = reader.GetOrdinal("ISBN");
        int ixPublishedYear = reader.GetOrdinal("PublishedYear");
        int ixQuantity = reader.GetOrdinal("Quantity");
        int ixAvailableQuantity = reader.GetOrdinal("AvailableQuantity");
        int ixCategoryId = reader.GetOrdinal("CategoryId");

        while (reader.Read())
        {
            books.Add(MapBook(
                reader, 
                ixId, 
                ixTitle, 
                ixAuthor, 
                ixISBN, 
                ixPublishedYear, 
                ixQuantity, 
                ixAvailableQuantity, 
                ixCategoryId));

        }

        return books;
    }

    public Book? GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id),
            "Id cannot be equal to or less than zero.");

        string sql = @"
            SELECT
                BookId,
                Title,
                Author,
                ISBN,
                PublishedYear,
                Quantity,
                AvailableQuantity,
                CategoryId
            FROM Books
            WHERE BookId = @BookId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@BookId", SqlDbType.Int).Value = id;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("BookId");
        int ixTitle = reader.GetOrdinal("Title");
        int ixAuthor = reader.GetOrdinal("Author");
        int ixISBN = reader.GetOrdinal("ISBN");
        int ixPublishedYear = reader.GetOrdinal("PublishedYear");
        int ixQuantity = reader.GetOrdinal("Quantity");
        int ixAvailableQuantity = reader.GetOrdinal("AvailableQuantity");
        int ixCategoryId = reader.GetOrdinal("CategoryId");

        return MapBook(
                reader, 
                ixId, 
                ixTitle, 
                ixAuthor, 
                ixISBN, 
                ixPublishedYear, 
                ixQuantity, 
                ixAvailableQuantity, 
                ixCategoryId);
    }


    public Book? GetByISBN(string isbn)
    {
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentNullException(nameof(isbn), "ISBN cannot be null");

        string sql = @"
            SELECT
                BookId,
                Title,
                Author,
                ISBN,
                PublishedYear,
                Quantity,
                AvailableQuantity,
                CategoryId
            FROM Books
            WHERE ISBN = @ISBN";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@ISBN", SqlDbType.NVarChar, 20).Value = isbn;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixId = reader.GetOrdinal("BookId");
        int ixTitle = reader.GetOrdinal("Title");
        int ixAuthor = reader.GetOrdinal("Author");
        int ixISBN = reader.GetOrdinal("ISBN");
        int ixPublishedYear = reader.GetOrdinal("PublishedYear");
        int ixQuantity = reader.GetOrdinal("Quantity");
        int ixAvailableQuantity = reader.GetOrdinal("AvailableQuantity");
        int ixCategoryId = reader.GetOrdinal("CategoryId");

        return MapBook(
                reader, 
                ixId, 
                ixTitle, 
                ixAuthor, 
                ixISBN, 
                ixPublishedYear, 
                ixQuantity, 
                ixAvailableQuantity, 
                ixCategoryId);
    }


    private static Book MapBook(
        SqlDataReader reader, 
        int ixId, 
        int ixTitle, 
        int ixAuthor, 
        int ixISBN, 
        int ixPublishedYear, 
        int ixQuantity, 
        int ixAvailableQuantity, 
        int ixCategoryId)
    {
        int id = reader.GetInt32(ixId);
        string title = reader.GetString(ixTitle);
        string author = reader.GetString(ixAuthor);
        string isbn = reader.GetString(ixISBN);
        int publishedYear = reader.GetInt32(ixPublishedYear);
        int quantity = reader.GetInt32(ixQuantity);
        int availableQuantity = reader.GetInt32(ixAvailableQuantity);
        int categoryId = reader.GetInt32(ixCategoryId);

        return new Book(
            id,
            title,
            author,
            isbn,
            publishedYear,
            quantity,
            availableQuantity,
            categoryId
        );
    }
    
}