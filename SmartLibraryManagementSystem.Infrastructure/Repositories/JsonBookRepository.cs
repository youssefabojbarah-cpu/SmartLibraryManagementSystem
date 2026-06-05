using Domain.Entities;
using System.Text.Json;
using Application.Interfaces;
using System.ComponentModel.DataAnnotations;
namespace Infrastructure.Repositories
{
    public class JsonBookRepository : IBookRepository
    {
        private const string FilePath = "books.json";

        private readonly List<Book> _books;

        public JsonBookRepository()
        {
            _books = LoadBooks();
        }

        private int GetNextId()
        {
            int maxId = 0;

            if (_books.Count == 0)
                return 1;

            foreach (Book book in _books)
            {
                if (maxId < book.Id)
                    maxId = book.Id;
            }

            return maxId + 1;
        }
        private List<Book> LoadBooks()
        {
            if (!File.Exists(FilePath))
                return new List<Book>();

            string json = File.ReadAllText(FilePath);

            if (string.IsNullOrWhiteSpace(json))
                return new List<Book>();

            List<Book>? books =
                JsonSerializer.Deserialize<List<Book>>(json);

            return books ?? new List<Book>();
        }

        private void SaveBooks()
        {
            string json = JsonSerializer.Serialize(
                _books,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(FilePath, json);
        }
        public void Add(Book book)
        {
            book.SetId(GetNextId());

            _books.Add(book);

            SaveBooks();
        }

        public void Remove(Book book)
        {
            _books.Remove(book);

            SaveBooks();
        }

        public Book? GetById(int id)
        {
            foreach (Book book in _books)
            {
                if (book.Id == id)
                    return book;
            }

            return null;
        }

        public Book? GetByISBN(string isbn)
        {

            foreach (Book book in _books)
            {
                if (book.ISBN.ToLower() == isbn.ToLower())
                {
                    return book;
                }
            }

            return null;
        }

        public IReadOnlyCollection<Book> GetAll()
        {
            return _books.AsReadOnly();
        }

        public void Update(Book book)
        {
            SaveBooks();
        }
        
    }
}