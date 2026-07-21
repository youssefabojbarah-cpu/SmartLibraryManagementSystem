namespace Domain.Entities;
public class BorrowRecord
{
    public int Id { get; private set; }
    
    public DateTime BorrowDate { get; private set; }

    public DateTime? ReturnDate { get; private set; }

    public int UserId { get; private set; }

    public int BookId { get; private set; }

    public BorrowRecord(int userId, int bookId)
    {
        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        if (bookId <= 0)
            throw new ArgumentOutOfRangeException(nameof(bookId));

        UserId = userId;
        BookId = bookId;
    }


    public BorrowRecord(
        int id, DateTime borrowDate, DateTime? returnDate, int userId, int bookId)
    {
        if (id <= 0)
            throw new ArgumentOutOfRangeException(nameof(id));

        if (userId <= 0)
            throw new ArgumentOutOfRangeException(nameof(userId));

        if (bookId <= 0)
            throw new ArgumentOutOfRangeException(nameof(bookId));

        Id = id;
        UserId = userId;
        BookId = bookId;
        BorrowDate = borrowDate;
        ReturnDate = returnDate;
    }


    public void ReturnBook()
    {
        if (ReturnDate is not null)
            throw new InvalidOperationException("Book has already been returned."); 
        
        ReturnDate = DateTime.Now;
    }

}
