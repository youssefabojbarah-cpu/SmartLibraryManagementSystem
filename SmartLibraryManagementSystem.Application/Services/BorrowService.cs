using Application.Interfaces;
using Domain.Entities;
namespace Application.Services;
public class BorrowService
{
    private readonly IBorrowRepository _borrowRepository;

    private readonly IBookRepository _bookRepository;

    private readonly IUserRepository _userRepository;

    
    public BorrowService(
        IBorrowRepository borrowRepository,
        IBookRepository bookRepository,
        IUserRepository userRepository)
    {
        _borrowRepository = borrowRepository;
        _bookRepository = bookRepository;
        _userRepository = userRepository;
    }


    public BorrowRecord GetBorrowRecordById(int id)
    {
        BorrowRecord? borrowRecord = _borrowRepository.GetById(id);
        
        if (borrowRecord is null)
            throw new InvalidOperationException("Borrow record not found.");
        
        return borrowRecord; 
    }


    public void AddBorrowRecord(BorrowRecord borrowRecord)
    {
        User? user = _userRepository.GetById(borrowRecord.UserId);

        Book? book = _bookRepository.GetById(borrowRecord.BookId);

        if (user is null)
            throw new InvalidOperationException("User not found");

        if (book is null)
            throw new InvalidOperationException("Book not found");
        
        if(!book.IsAvailable())
            throw new InvalidOperationException("Book is not available.");

        _borrowRepository.Add(borrowRecord);
    }


    public IReadOnlyCollection<BorrowRecord> GetAllBorrowRecords() => _borrowRepository.GetAll();


    public void ReturnBook(int borrowRecordId)
    {
        BorrowRecord borrowRecord = GetBorrowRecordById(borrowRecordId);

        if (borrowRecord.ReturnDate is not null)
            throw new InvalidOperationException("Book already returned.");

        _borrowRepository.ReturnBook(borrowRecordId);
    }

    
    public IReadOnlyCollection<BorrowRecord> GetActiveBorrowRecords()
    {
        return _borrowRepository.GetActive();
    }
      
}
