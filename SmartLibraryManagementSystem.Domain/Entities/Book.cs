namespace Domain.Entities
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string ISBN { get; private set; }
        public Category Category { get; private set; }
        public int Quantity { get; private set; }
        public int AvailableQuantity { get; private set; }
        public int PublishedYear { get; private set; }

        public Book(string title, string author, string isbn, Category category, int quantity, int publishedYear)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException($"{nameof(title)} cannot be empty.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException($"{nameof(author)} cannot be empty.");
            
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN cannot be empty.");

            if (category is null)
                throw new ArgumentNullException(nameof(category));
            
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException("Quantity must be greater than 0.");

            if (publishedYear < 1900 || publishedYear > DateTime.Now.Year)
                throw new ArgumentException("Invalid published year.");

            Title = title;
            Author = author;
            ISBN = isbn;
            Category = category;
            Quantity = quantity;
            AvailableQuantity = quantity;
            PublishedYear = publishedYear; 
        }

        public Book(int id, string title, string author, string isbn, Category category, int quantity, int publishedYear)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id),
                "Id Cannot Not Be Less Than Or Uqual Zero");

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException($"{nameof(title)} cannot be empty.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException($"{nameof(author)} cannot be empty.");
            
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN cannot be empty.");

            if (category is null)
                throw new ArgumentNullException(nameof(category));
            
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException("Quantity must be greater than 0.");

            if (publishedYear < 1900 || publishedYear > DateTime.Now.Year)
                throw new ArgumentException("Invalid published year.");

            Id = id;
            Title = title;
            Author = author;
            ISBN = isbn;
            Category = category;
            Quantity = quantity;
            AvailableQuantity = quantity;
            PublishedYear = publishedYear; 
        }

        public bool IsAvailable()
        {
            return AvailableQuantity > 0;   
        }

        public void DecreaseQuantity()
        {
            if (AvailableQuantity <= 0)
            throw new InvalidOperationException("Book is not available.");

            AvailableQuantity--;
        }

        public void IncreaseQuantity(int amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Invalid amount");
            
            Quantity += amount;
            AvailableQuantity += amount;
        }
        
        public void ReturnBook()
        {
            if (AvailableQuantity >= Quantity)
            throw new InvalidOperationException("All copies are already available.");
            
            AvailableQuantity++;
        }
    }
}