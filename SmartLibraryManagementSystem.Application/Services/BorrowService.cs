using Application.Interfaces;
using Domain.Entities;
namespace Application.Services
{
    public class BorrowService
    {
        private readonly IBorrowRepository _borrowRepository;

        public BorrowService(IBorrowRepository borrowRepository)
        {
            _borrowRepository = borrowRepository;
        }


        public BorrowRecord? FindBorrowRecordById(int id)
        {
            return _borrowRepository.GetById(id);
        }
        
        private BorrowRecord GetBorrowRecordOrThrow(int id)
        {
            BorrowRecord? borrowRecord = FindBorrowRecordById(id);
            
            if (borrowRecord is null)
                throw new InvalidOperationException("Borrow record not found.");
            
            return borrowRecord;
        }

        public void AddBorrowRecord(BorrowRecord borrowRecord)
        {
            if (borrowRecord is null)
                throw new ArgumentNullException(nameof(borrowRecord));

            if (!borrowRecord.Book.IsAvailable())
                throw new InvalidOperationException("Book not available.");
            
            
            borrowRecord.Book.DecreaseQuantity();

            _borrowRepository.Add(borrowRecord);
        }

        public IReadOnlyCollection<BorrowRecord> GetAllBorrowRecords()
        {
            return _borrowRepository.GetAll();
        }

        public void ReturnBook(int borrowRecordId)
        {
            BorrowRecord borrowRecord =
                GetBorrowRecordOrThrow(borrowRecordId);

            borrowRecord.ReturnBook();

            borrowRecord.Book.ReturnBook();

            _borrowRepository.Update(borrowRecord);
        }

        public IReadOnlyCollection<BorrowRecord> GetActiveBorrowRecords()
        {
            List<BorrowRecord> activeRecords =
                new List<BorrowRecord>();

            foreach (BorrowRecord borrowRecord in _borrowRepository.GetAll())
            {
                if (borrowRecord.ReturnDate is null)
                    activeRecords.Add(borrowRecord);
            }

            return activeRecords;
        }
        
    }
}