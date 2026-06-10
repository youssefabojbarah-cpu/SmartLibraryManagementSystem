namespace Infrastructure.Repositories
{
    public class BorrowRecordData
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int BookId { get; set; }

        public DateTime BorrowDate { get; set; }

        public DateTime? ReturnDate { get; set; }

        public BorrowRecordData(
            int id,
            int userId,
            int bookId,
            DateTime borrowDate,
            DateTime? returnDate)
        {
            Id = id;
            BookId = bookId;
            UserId = userId;
            BorrowDate = borrowDate;
            ReturnDate = returnDate;
        }
    }
}