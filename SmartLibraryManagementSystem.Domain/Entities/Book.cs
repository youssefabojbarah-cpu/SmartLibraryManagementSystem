namespace Domain.Entities;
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


    public Book(string title, string author, string isbn, int publishedYear, int quantity, int categoryId)
    {
        if (string.IsNullOrWhiteSpace(author))
            throw new ArgumentException($"{nameof(author)} cannot be empty.");
        
        if (string.IsNullOrWhiteSpace(isbn))
            throw new ArgumentException("ISBN cannot be empty.");

        if (publishedYear < 1900 || publishedYear > DateTime.Now.Year)
            throw new ArgumentException("Invalid published year.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException("Quantity must be greater than 0.");
        
        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        Title = title;
        Author = author;
        ISBN = isbn;
        PublishedYear = publishedYear; 
        Quantity = quantity;
        AvailableQuantity = quantity;
        CategoryId = categoryId;
    }


    public Book(int id, string title, string author, string isbn,  int publishedYear, int quantity, int availableQuantity, int categoryId)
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

        if (publishedYear < 1900 || publishedYear > DateTime.Now.Year)
            throw new ArgumentException("Invalid published year.");

        if (quantity <= 0)
            throw new ArgumentOutOfRangeException("Quantity must be greater than 0.");

        if (categoryId <= 0)
            throw new ArgumentOutOfRangeException(nameof(categoryId));

        Id = id;
        Title = title;
        Author = author;
        ISBN = isbn;
        PublishedYear = publishedYear; 
        Quantity = quantity;
        AvailableQuantity = availableQuantity;
        CategoryId = categoryId;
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
