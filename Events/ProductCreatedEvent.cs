using System;

namespace ProductManagement.Events
{
    public record ProductCreatedEvent(Guid Id, string Name, decimal Price);
}
