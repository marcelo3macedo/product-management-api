using System;

namespace ProductManagement.Events
{
    public record StockMovementCreatedEvent(
        Guid Id,
        Guid ProductId,
        int Quantity,
        string Type,
        string Reason,
        DateTime CreatedAt
    );
}
