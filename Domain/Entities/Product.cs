using System;

namespace ProductManagement.Domain.Entities
{
    public class Product
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public Guid? CategoryId { get; private set; }
        public Category? Category { get; private set; }
        public DateTime CreatedAt { get; private set; }

        private Product() { }

        public Product(Guid id, string name, string description, decimal price, Guid? categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.", nameof(name));
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(price));

            Id = id;
            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
            CreatedAt = DateTime.UtcNow;
        }

        public void Update(string name, string description, decimal price, Guid? categoryId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name cannot be empty.", nameof(name));
            if (price < 0)
                throw new ArgumentException("Price cannot be negative.", nameof(price));

            Name = name;
            Description = description;
            Price = price;
            CategoryId = categoryId;
        }
    }
}
