using System;

namespace ProductManagement.Domain.Entities
{
    public class StockMovement
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public Product? Product { get; private set; }
        public int Quantity { get; private set; }
        public string Type { get; private set; } = string.Empty; // "Input" or "Output"
        public string Reason { get; private set; } = string.Empty;
        public DateTime CreatedAt { get; private set; }

        private StockMovement() { }

        public StockMovement(Guid id, Guid productId, int quantity, string type, string reason)
        {
            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
            if (string.IsNullOrWhiteSpace(type) || (type != "Input" && type != "Output"))
                throw new ArgumentException("Type must be either 'Input' or 'Output'.", nameof(type));

            Id = id;
            ProductId = productId;
            Quantity = type == "Input" ? quantity : -quantity;
            Type = type;
            Reason = reason;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
