using Domain.Entities;

namespace Application.Services
{
    public class BookService
    {
        private int _nextId = 0;
        private readonly List<Book> _books;
        public BookService()
        {
            _books = new List<Book>();
        }

        private int GetNextId() => ++_nextId;

        public Book? FindBookById(int id)
        {
            foreach (var book in _books)
            {
                if (book.Id == id)
                    return book;
            }

            return null;
        }

        private Book GetBookOrThrow(int id)
        {
            Book? book = FindBookById(id);

            if (book is null)
                throw new InvalidOperationException("Book not found.");

            return book;
        }

        public void AddBook(Book book)
        {
            if (book is null)
                throw new ArgumentNullException(nameof(book));

            foreach(Book b in _books)
            {
                if (book.ISBN == b.ISBN)
                    throw new ArgumentException("A book with the same ISBN already exists.");
            }

            book.SetId(GetNextId());
            _books.Add(book);
        }

        public void RemoveBook(int id)
        {
            Book book = GetBookOrThrow(id);

            _books.Remove(book);
        }

        public void ChangeTitle(int id, string newTitle)
        {
            Book book = GetBookOrThrow(id);

            book.ChangeTitle(newTitle);
        }

        public void ChangeAuthor(int id, string newAuthor)
        {
            Book book = GetBookOrThrow(id);
            
            book.ChangeAuthor(newAuthor);
        }

        public void ChangeCategory(int id, Category newCategory)
        {
            Book book = GetBookOrThrow(id);
            
            book.ChangeCategory(newCategory);
        }

        public void ChangePublishedYear(int id, int newPublishedYear)
        {
            Book book = GetBookOrThrow(id);
                
            book.ChangePublishedYear(newPublishedYear);
        }
        public IReadOnlyCollection<Book> GetAllBooks()
        {
            return _books;
        }
        public Book? SearchByTitle(string title)
        {
            foreach (Book book in _books)
            {
                if (book.Title.ToLower() == title.ToLower())
                    return book;
            }
            return null;
        }
        public IReadOnlyCollection<Book> SearchByAuthor(string Author)
        {
            List<Book> booksByAuthor = new List<Book>();

            foreach (Book book in _books)
            {
                if (book.Author.ToLower() == Author.ToLower())
                    booksByAuthor.Add(book);
            }

            return booksByAuthor;
        }
        
        
    }
}