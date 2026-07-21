using Microsoft.Data.SqlClient;
using Infrastructure.Database;
using Application.Interfaces;
using Domain.Entities;
using System.Data;

namespace Infrastructure.Repositories;

public class BorrowRepository : IBorrowRepository
{
    readonly SqlConnectionFactory _connectionFactory;

    public BorrowRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    

    public void Add(BorrowRecord borrowRecord)
    {
        if (borrowRecord is null)
            throw new ArgumentNullException(nameof(borrowRecord));

        string sql1 = @"
            UPDATE Books
            SET AvailableQuantity = AvailableQuantity - 1
            WHERE BookId = @BookId
            AND AvailableQuantity > 0;";

        string sql2 = @"
            INSERT INTO BorrowRecords (
            ReturnDate,
            UserId,
            BookId)

            VALUES ( 
            @ReturnDate, 
            @UserId, 
            @BookId);";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand command1 = new SqlCommand(sql1, connection);

            command1.Transaction = transaction;

            command1.Parameters.Add("@BookId", SqlDbType.Int).Value = borrowRecord.BookId;

            int affectedRows = command1.ExecuteNonQuery();

            if (affectedRows == 0)
                throw new InvalidOperationException("Book is not available.");

            using SqlCommand command2 = new SqlCommand(sql2, connection);

            command2.Transaction = transaction;

            if(borrowRecord.ReturnDate == null)
                command2.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = DBNull.Value;

            else
                command2.Parameters.Add("@ReturnDate", SqlDbType.DateTime2).Value = borrowRecord.ReturnDate;


            command2.Parameters.Add("@BookId", SqlDbType.Int).Value = borrowRecord.BookId;
            command2.Parameters.Add("@UserId", SqlDbType.Int).Value = borrowRecord.UserId;

            command2.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            
            throw;
        }
    }


    public void Remove(int id)
    {
        BorrowRecord? borrowRecord = GetById(id);

        if (borrowRecord is null)
            throw new InvalidOperationException("Borrow record not found.");
        
        int bookId = borrowRecord.BookId;

        string sql1 = @"
            UPDATE Books
            SET AvailableQuantity = AvailableQuantity + 1
            WHERE BookId = @BookId;";

        string sql2 = @"
            DELETE FROM BorrowRecords
            WHERE BorrowRecordId = @BorrowRecordId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand command1 = new SqlCommand(sql1, connection);

            command1.Parameters.Add("@BookId", SqlDbType.Int).Value = bookId;

            command1.Transaction = transaction;

            command1.ExecuteNonQuery();

            using SqlCommand command2 = new SqlCommand(sql2, connection);

            command2.Parameters.Add("@BorrowRecordId", SqlDbType.Int).Value = id;

            command2.Transaction = transaction;

            command2.ExecuteNonQuery();

            transaction.Commit();

        }
        catch
        {
            transaction.Rollback();

            throw;
        }
         
    }


    public BorrowRecord? GetById(int id)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        string sql = @"  
            SELECT 
                BorrowRecordId,
                BorrowDate,
                ReturnDate,
                UserId,
                BookId
            FROM BorrowRecords
            WHERE BorrowRecordId = @BorrowRecordId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        command.Parameters.Add("@BorrowRecordId", SqlDbType.Int).Value = id;

        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.Read())
            return null;

        int ixid = reader.GetOrdinal("BorrowRecordId");
        int ixBorrowDate = reader.GetOrdinal("BorrowDate");
        int ixReturnDate = reader.GetOrdinal("ReturnDate");
        int ixUserId = reader.GetOrdinal("UserId");
        int ixBookId = reader.GetOrdinal("BookId");

        return MapBorrowRecord(
            reader, 
            ixid, 
            ixBorrowDate, 
            ixReturnDate, 
            ixUserId, 
            ixBookId);
    }


    public void ReturnBook(int borrowRecordId)
    {
        if (borrowRecordId <= 0)
            throw new ArgumentOutOfRangeException(nameof(borrowRecordId));

        BorrowRecord? borrow = GetById(borrowRecordId);

        string sql1 = @"
            UPDATE Books
            SET AvailableQuantity = AvailableQuantity + 1
            WHERE BookId = @BookId";

        string sql2 = @"
            UPDATE BorrowRecords
            SET ReturnDate = SYSDATETIME()
            WHERE BorrowRecordId = @BorrowRecordId;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlTransaction transaction = connection.BeginTransaction();

        try
        {
            using SqlCommand command1 = new SqlCommand(sql1, connection);

            command1.Parameters.Add("@BookId", SqlDbType.Int).Value = borrow.BookId;

            command1.Transaction = transaction;

            int affectedRows1 = command1.ExecuteNonQuery();

            if (affectedRows1 == 0)
                throw new InvalidOperationException("Book is not available.");

            using SqlCommand command2 = new SqlCommand(sql2, connection);

            command2.Parameters.Add("@BorrowRecordId", SqlDbType.Int).Value = borrowRecordId;

            command2.Transaction = transaction;

            command2.ExecuteNonQuery();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            
            throw;
        }
    }


    public IReadOnlyCollection<BorrowRecord> GetAll()
    {
        List<BorrowRecord> borrows = new List<BorrowRecord>();

        string sql = @"
            SELECT 
                BorrowRecordId,
                BorrowDate,
                ReturnDate,
                UserId,
                BookId
            FROM BorrowRecords;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

        using SqlDataReader reader = command.ExecuteReader();

        int ixid = reader.GetOrdinal("BorrowRecordId");
        int ixBorrowDate = reader.GetOrdinal("BorrowDate");
        int ixReturnDate = reader.GetOrdinal("ReturnDate");
        int ixUserId = reader.GetOrdinal("UserId");
        int ixBookId = reader.GetOrdinal("BookId");

        while (reader.Read())
        {
            borrows.Add(MapBorrowRecord(
            reader, 
            ixid, 
            ixBorrowDate, 
            ixReturnDate, 
            ixUserId, 
            ixBookId));
        }

        return borrows;
    }


    private static BorrowRecord MapBorrowRecord(
        SqlDataReader reader, 
        int ixid, 
        int ixBorrowDate, 
        int ixReturnDate, 
        int ixUserId, 
        int ixBookId)
    {
        int id = reader.GetInt32(ixid);
        DateTime borrowDate = reader.GetDateTime(ixBorrowDate);

        DateTime? returnDate = 
            reader.IsDBNull(ixReturnDate)
            ? null 
            : reader.GetDateTime(ixReturnDate);

        int userId = reader.GetInt32(ixUserId);
        int bookId = reader.GetInt32(ixBookId);

        return new BorrowRecord(id, borrowDate, returnDate, userId, bookId);
    }


    public IReadOnlyCollection<BorrowRecord> GetActive()
    {
        List<BorrowRecord> borrows = new List<BorrowRecord>();

        string sql = @"
            SELECT 
                BorrowRecordId,
                BorrowDate,
                ReturnDate,
                UserId,
                BookId
            FROM BorrowRecords
            WHERE ReturnDate IS NULL;";

        using SqlConnection connection = _connectionFactory.CreateConnection();

        connection.Open();

        using SqlCommand command = new SqlCommand(sql, connection);

         using SqlDataReader reader = command.ExecuteReader();

        int ixid = reader.GetOrdinal("BorrowRecordId");
        int ixBorrowDate = reader.GetOrdinal("BorrowDate");
        int ixReturnDate = reader.GetOrdinal("ReturnDate");
        int ixUserId = reader.GetOrdinal("UserId");
        int ixBookId = reader.GetOrdinal("BookId");

        while (reader.Read())
        {
            borrows.Add(MapBorrowRecord(
            reader, 
            ixid, 
            ixBorrowDate, 
            ixReturnDate, 
            ixUserId, 
            ixBookId));
        }

        return borrows;
    }
}