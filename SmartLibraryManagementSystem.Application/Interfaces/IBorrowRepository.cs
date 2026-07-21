using Domain.Entities;
namespace Application.Interfaces;
public interface IBorrowRepository
{
    void Add(BorrowRecord borrowRecord);

    void Remove(int borrowRecordId);

    void ReturnBook(int borrowRecordId);

    BorrowRecord? GetById(int id);

    IReadOnlyCollection<BorrowRecord> GetAll();

    IReadOnlyCollection<BorrowRecord> GetActive();
}
