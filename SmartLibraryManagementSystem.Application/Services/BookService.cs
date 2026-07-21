using Domain.Entities;
using Application.Interfaces;
namespace Application.Services;

public class BookService
{
    private readonly IBookRepository _bookRepository;


    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
    }


    public Book GetBookById(int id)
    {
        Book? book = _bookRepository.GetById(id);

        if (book is null)
            throw new InvalidOperationException("Book not found.");

        return book;
    }


    public void AddBook(Book book)
    {
        if (_bookRepository.GetByISBN(book.ISBN) is not null)
            throw new ArgumentException(
                "A book with the same ISBN already exists.");

        _bookRepository.Add(book);
    }


    public void RemoveBook(int id)
    {
        _bookRepository.Remove(id);
    }
    
        
    public IReadOnlyCollection<Book> GetAllBooks() => _bookRepository.GetAll();

}
