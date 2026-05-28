namespace Domain.Entities
{
    public class Book
    {
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string Author { get; private set; }
        public string ISBN { get; private set; }
        public int CategoryId { get; private set; }
        public int Quantity { get; private set; }
        public int AvailableQuantity { get; private set; }
        public int PublishedYear { get; private set; }

        public Book(string title, string author, string isbn, int categoryId, int quantity, int publishedYear)
        {
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException($"{nameof(title)} cannot be empty.");

            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException($"{nameof(author)} cannot be empty.");
            
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("Invalid ISBN");
            
            if (categoryId <= 0)
                throw new ArgumentOutOfRangeException("CategoryId must be greater than 0.");
            
            if (quantity <= 0)
                throw new ArgumentOutOfRangeException(nameof(quantity)+" Invalid quantity ! Can not be letter than 1");

            if (publishedYear < 1900 || publishedYear > DateTime.Now.Year)
                throw new ArgumentException("Invalid published year.");

            Title = title;
            Author = author;
            ISBN = isbn;
            CategoryId = categoryId;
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
    }
}