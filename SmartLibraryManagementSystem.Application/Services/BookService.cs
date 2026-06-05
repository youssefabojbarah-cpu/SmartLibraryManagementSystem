using Domain.Entities;
using Application.Interfaces;
namespace Application.Services
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;
        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository;
        }

        public Book? FindBookById(int id)
        {
            return _bookRepository.GetById(id);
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

            if (_bookRepository.GetByISBN(book.ISBN) is not null)
                throw new ArgumentException(
                    "A book with the same ISBN already exists.");

            _bookRepository.Add(book);
        }

        public void RemoveBook(int id)
        {
            Book book = GetBookOrThrow(id);

            _bookRepository.Remove(book);
        }

        public void ChangeTitle(int id, string newTitle)
        {
            Book book = GetBookOrThrow(id);

            book.ChangeTitle(newTitle);

            _bookRepository.Update(book);
        }

        public void ChangeAuthor(int id, string newAuthor)
        {
            Book book = GetBookOrThrow(id);
            
            book.ChangeAuthor(newAuthor);

            _bookRepository.Update(book);
        }

        public void ChangeCategory(int id, Category newCategory)
        {
            Book book = GetBookOrThrow(id);
            
            book.ChangeCategory(newCategory);

            _bookRepository.Update(book);
        }

        public void ChangePublishedYear(int id, int newPublishedYear)
        {
            Book book = GetBookOrThrow(id);
                
            book.ChangePublishedYear(newPublishedYear);

            _bookRepository.Update(book);
        }
        public IReadOnlyCollection<Book> GetAllBooks()
        {
            return _bookRepository.GetAll();
        }
        public Book? SearchByTitle(string title)
        {
            foreach (Book book in _bookRepository.GetAll())
            {
                if (book.Title.ToLower() == title.ToLower())
                    return book;
            }
            return null;
        }
        public IReadOnlyCollection<Book> SearchByAuthor(string Author)
        {
            List<Book> booksByAuthor = new List<Book>();

            foreach (Book book in _bookRepository.GetAll())
            {
                if (book.Author.ToLower() == Author.ToLower())
                    booksByAuthor.Add(book);
            }

            return booksByAuthor;
        }
        
        
    }
}