using Domain.Entities;
namespace Application.Services
{
    public class BorrowService
    {
        private int _nextId = 0;
        private readonly List<BorrowRecord> _borrowRecords;

        public BorrowService()
        {
            _borrowRecords = new List<BorrowRecord>();
        }

        private int GetNextId() => ++_nextId;

        public BorrowRecord? FindBorrowRecordById(int id)
        {
            foreach(var borrowRecord in _borrowRecords)
            {
                if (borrowRecord.Id == id)
                    return borrowRecord;
            }
            return null;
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
            
            borrowRecord.SetId(GetNextId());
            
            borrowRecord.Book.DecreaseQuantity();

            _borrowRecords.Add(borrowRecord);
        }

        public IReadOnlyCollection<BorrowRecord> GetAllBorrowRecords()
        {
            return _borrowRecords;
        }

        public void ReturnBook(int borrowRecordId)
        {
            BorrowRecord borrowRecord =
                GetBorrowRecordOrThrow(borrowRecordId);

            borrowRecord.ReturnBook();

            borrowRecord.Book.ReturnBook();
        }

        public IReadOnlyCollection<BorrowRecord> GetActiveBorrowRecords()
        {
            List<BorrowRecord> activeRecords =
                new List<BorrowRecord>();

            foreach (BorrowRecord borrowRecord in _borrowRecords)
            {
                if (borrowRecord.ReturnDate is null)
                    activeRecords.Add(borrowRecord);
            }

            return activeRecords;
        }
        
    }
}