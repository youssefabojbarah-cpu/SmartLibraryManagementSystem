using Domain.Entities;
namespace Application.Interfaces
{
    public interface IBorrowRepository
    {
        void Add(BorrowRecord borrowRecord);

        void Remove(BorrowRecord borrowRecord);

        BorrowRecord? GetById(int id);

        IReadOnlyCollection<BorrowRecord> GetAll();
    }
}