using Domain.Entities;
namespace Application.Interfaces
{
    public interface IBorrowRepository
    {
        void Add(BorrowRecord borrowRecord);

        void Remove(BorrowRecord borrowRecord);

        void Update(BorrowRecord borrowRecord);

        BorrowRecord? GetById(int id);

        IReadOnlyCollection<BorrowRecord> GetAll();
    }
}