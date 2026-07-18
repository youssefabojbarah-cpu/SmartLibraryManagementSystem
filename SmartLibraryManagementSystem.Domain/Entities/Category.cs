namespace Domain.Entities
{
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; private set; }
        public string? Description { get; private set; }

        public Category(string name, string? description = null)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            Name = name;
            Description = description;         
        }

        public Category(int id, string name, string? description = null)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id),
                "Id Cannot Not Be Less Than Or Uqual Zero");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Category name cannot be empty.");

            Id = id;
            Name = name;
            Description = description;         
        }
    }
}