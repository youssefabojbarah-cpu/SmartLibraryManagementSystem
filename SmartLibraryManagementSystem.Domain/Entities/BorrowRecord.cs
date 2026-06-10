namespace Domain.Entities
{
    public class BorrowRecord
    {
        public int Id { get; private set; }
        public User User { get; private set; }
        public Book Book { get; private set; }
        public DateTime BorrowDate { get; private set; }
        public DateTime? ReturnDate { get; private set; }

        public BorrowRecord(User user, Book book)
        {
            if (user is null)
                throw new ArgumentNullException(nameof(user));

            if (book is null)
                throw new ArgumentNullException(nameof(book));

            User = user;
            Book = book;
            BorrowDate = DateTime.Now;
        }

        public BorrowRecord(
            int id ,User user, Book book, DateTime borrowDate ,DateTime? returnDate)
        {
            if (user is null)
                throw new ArgumentNullException(nameof(user));

            if (book is null)
                throw new ArgumentNullException(nameof(book));
                
            Id = id;
            User = user;
            Book = book;
            BorrowDate = borrowDate;
            ReturnDate = returnDate;
        }

        public void ReturnBook()
        {
            if (ReturnDate is not null)
                throw new InvalidOperationException("Book has already been returned."); 
            
            ReturnDate = DateTime.Now;
        }

        public void SetId(int id)
        {
            Id = id;
        }

    }
}