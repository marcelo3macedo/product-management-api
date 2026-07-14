using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Logging;
using ProductManagement.Events;

namespace ProductManagement.Infrastructure.Messaging.Consumers
{
    public class ProductCreatedConsumer : IConsumer<ProductCreatedEvent>
    {
        private readonly ILogger<ProductCreatedConsumer> _logger;

        public ProductCreatedConsumer(ILogger<ProductCreatedConsumer> logger)
        {
            _logger = logger;
        }

        public Task Consume(ConsumeContext<ProductCreatedEvent> context)
        {
            var message = context.Message;
            _logger.LogInformation(">>> [RabbitMQ] ProductCreatedConsumer received message: Product ID: {ProductId}, Name: {ProductName}, Price: {ProductPrice}", 
                message.Id, message.Name, message.Price);
            return Task.CompletedTask;
        }
    }
}
