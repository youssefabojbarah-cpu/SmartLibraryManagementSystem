using Domain.Entities;
namespace Application.Interfaces
{
    public interface IBookRepository
    {
        void Add(Book book);

        void Remove(Book book);

        void Update(Book book);

        Book? GetById(int id);

        Book? GetByISBN(string isbn);

        IReadOnlyCollection<Book> GetAll();
    }
}