using Domain.Entities;
namespace Application.Interfaces
{
    public interface IBookRepository
    {
        void Add(Book book);

        void Remove(int bookId);
        
        Book? GetById(int id);

        Book? GetByISBN(string isbn);

        IReadOnlyCollection<Book> GetAll();
    }
}