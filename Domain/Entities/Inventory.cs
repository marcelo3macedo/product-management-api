using System;

namespace ProductManagement.Domain.Entities
{
    public class Inventory
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public Product? Product { get; private set; }
        public int Quantity { get; private set; }
        public int MinStockLevel { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private Inventory() { }

        public Inventory(Guid id, Guid productId, int initialQuantity, int minStockLevel)
        {
            if (initialQuantity < 0)
                throw new ArgumentException("Initial quantity cannot be negative.", nameof(initialQuantity));
            if (minStockLevel < 0)
                throw new ArgumentException("Minimum stock level cannot be negative.", nameof(minStockLevel));

            Id = id;
            ProductId = productId;
            Quantity = initialQuantity;
            MinStockLevel = minStockLevel;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateMinStockLevel(int minStockLevel)
        {
            if (minStockLevel < 0)
                throw new ArgumentException("Minimum stock level cannot be negative.", nameof(minStockLevel));

            MinStockLevel = minStockLevel;
            UpdatedAt = DateTime.UtcNow;
        }

        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity to add must be greater than zero.", nameof(quantity));

            Quantity += quantity;
            UpdatedAt = DateTime.UtcNow;
        }

        public void RemoveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity to remove must be greater than zero.", nameof(quantity));
            if (Quantity < quantity)
                throw new InvalidOperationException($"Insufficient stock. Current stock is {Quantity}, requested output is {quantity}.");

            Quantity -= quantity;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}
