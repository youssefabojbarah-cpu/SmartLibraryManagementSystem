using Domain.Entities;

namespace Application.Services
{
    public class BookService
    {
        private readonly List<Book> _books;
        public BookService()
        {
            _books = new List<Book>();
        }
        public void AddBook(Book book)
        {
            if (book is null)
                throw new ArgumentException("Book cannot be empty.");

            foreach(Book b in _books)
            {
                if (book.ISBN == b.ISBN)
                    throw new ArgumentException("A book with the same ISBN already exists.");
            }
            _books.Add(book);
        }

        public Book? FindBookById(int id)
        {
            foreach (var book in _books)
            {
                if (book.Id == id)
                    return book;
            }

            return null;
        }

        public void RemoveBook(int id)
        {
            Book? book = FindBookById(id);
            if (book is null)
                throw new InvalidOperationException("Book not found.");

            _books.Remove(book);
        }

        public void ChangeTitle(int id, string newTitle)
        {
            Book? book = FindBookById(id);
            if (book is null)
                throw new InvalidOperationException("Book not found.");

            book.ChangeTitle(newTitle);
        }

        public void ChangeAuthor(int id, string newAuthor)
        {
            Book? book = FindBookById(id);
            if (book is null)
                throw new InvalidOperationException("Book not found.");
            
            book.ChangeAuthor(newAuthor);
        }

        public void ChangeCategory(int id, Category newCategory)
        {
            Book? book = FindBookById(id);
            if (book is null)
                throw new InvalidOperationException("Book not found.");
            
            book.ChangeCategory(newCategory);
        }

        public void ChangePublishedYear(int id, int newPublishedYear)
        {
            Book? book = FindBookById(id);
            if (book is null)
                throw new InvalidOperationException("Book not found.");
                
            book.ChangePublishedYear(newPublishedYear);
        }
        
    }
}