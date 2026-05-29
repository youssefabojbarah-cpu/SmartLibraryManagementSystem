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
            if (_books.Contains(book))
                return;
            _books.Add(book);
        }
        public void RemoveBook(int id)
        {
            foreach (Book book in _books)
            {
                if (book.Id == id)
                {
                   _books.Remove(book);
                   return;
                }
            }
        }
        public void UpdateBook(Book book)
        {
            
        }
    }
}