using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Logging;
using ProductManagement.Events;

namespace ProductManagement.Infrastructure.Messaging.Consumers
{
    public class StockMovementCreatedConsumer : IConsumer<StockMovementCreatedEvent>
    {
        private readonly ILogger<StockMovementCreatedConsumer> _logger;

        public StockMovementCreatedConsumer(ILogger<StockMovementCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<StockMovementCreatedEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation(">>> [RabbitMQ] StockMovementCreatedConsumer received message: Movement ID: {MovementId}, Product ID: {ProductId}, Quantity: {Quantity}, Type: {Type}, Reason: {Reason}", 
                message.Id, message.ProductId, message.Quantity, message.Type, message.Reason);
            return Task.CompletedTask;
        }
    }
}
