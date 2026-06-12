using Domain.Entities;
using Application.Interfaces;
using System.Text.Json;

namespace Infrastructure.Repositories
{
    public class JsonBorrowRepository : IBorrowRepository
    {
        private const string FilePath = "Data/borrowRecords.json";

        private readonly IUserRepository _userRepository;

        private readonly IBookRepository _bookRepository;

        private readonly List<BorrowRecord> _borrowRecords;
        
        public JsonBorrowRepository(
            IUserRepository userRepository, IBookRepository bookRepository)
        {
            _userRepository = userRepository;
            _bookRepository = bookRepository;

            _borrowRecords = LoadBorrowRecords();
        }
        private List<BorrowRecord> LoadBorrowRecords()
        {
            if (!File.Exists(FilePath))
                return new List<BorrowRecord>();
            
            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<BorrowRecord>();
            
            List<BorrowRecordData>? borrowRecords = JsonSerializer.Deserialize<List<BorrowRecordData>>(json);

            if (borrowRecords is null)
                return new List<BorrowRecord>();

            List<BorrowRecord> borrows = new List<BorrowRecord>();

            foreach (BorrowRecordData borrowRecordData in borrowRecords)
            {
                Book? book = _bookRepository.GetById(borrowRecordData.BookId);
                User? user = _userRepository.GetById(borrowRecordData.UserId);

                if (user is null || book is null)
                    throw new InvalidOperationException(
                        "Borrow record references a missing user or book.");

                BorrowRecord borrowRecord = new BorrowRecord(
                    borrowRecordData.Id, user, book, borrowRecordData.BorrowDate, borrowRecordData.ReturnDate);
                borrows.Add(borrowRecord); 
            }

            return borrows;
        }

        private void SaveBorrowRecords()
        {
            List<BorrowRecordData> borrowRecordDatas = new List<BorrowRecordData>();
            
            foreach (BorrowRecord borrowRecord in _borrowRecords)
            {
                BorrowRecordData borrowRecordData = new BorrowRecordData(borrowRecord.Id, borrowRecord.User.Id, borrowRecord.Book.Id, borrowRecord.BorrowDate, borrowRecord.ReturnDate);
                borrowRecordDatas.Add(borrowRecordData);
            }

            string json = JsonSerializer.Serialize(
                borrowRecordDatas,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                }
            );

            File.WriteAllText(FilePath, json);
            
        }

        private int GetNextId()
        {
            int maxId = 0;

            if (_borrowRecords.Count == 0)
                return 1;

            foreach (BorrowRecord borrowRecord in _borrowRecords)
            {
                if (borrowRecord.Id > maxId)
                    maxId = borrowRecord.Id;
            }

            return maxId + 1;
        }

        public void Add(BorrowRecord borrowRecord)
        {
            if (borrowRecord is null)
                throw new ArgumentNullException(nameof(borrowRecord));

            borrowRecord.SetId(GetNextId());

            _borrowRecords.Add(borrowRecord);

            SaveBorrowRecords();
        }

        public void Remove(BorrowRecord borrowRecord)
        {
            _borrowRecords.Remove(borrowRecord);

            SaveBorrowRecords();
        }

        public void Update(BorrowRecord borrowRecord)
        {
            SaveBorrowRecords();
        }

        public BorrowRecord? GetById(int id)
        {
            foreach (BorrowRecord borrowRecord in _borrowRecords)
            {
                if (borrowRecord.Id == id)
                    return borrowRecord;
            }

            return null;
        }

        public IReadOnlyCollection<BorrowRecord> GetAll()
        {
            return _borrowRecords.AsReadOnly();
        }
    }
}