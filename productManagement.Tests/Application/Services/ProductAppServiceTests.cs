using Xunit;
using Moq;
using MassTransit;
using Microsoft.Extensions.Logging;
using ProductManagement.Application.Services;
using ProductManagement.Application.DTOs;
using ProductManagement.Domain.Repositories;
using ProductManagement.Domain.Entities;
using ProductManagement.Events;
using System;
using System.Threading.Tasks;

namespace ProductManagement.Tests.Application.Services
{
    public class ProductAppServiceTests
    {
        [Fact]
        public async Task CreateAsync_ShouldAddProductAndInventory_AndPublishEvent()
        {
            // Arrange
            var productRepositoryMock = new Mock<IProductRepository>();
            var inventoryRepositoryMock = new Mock<IInventoryRepository>();
            var publishEndpointMock = new Mock<IPublishEndpoint>();
            var loggerMock = new Mock<ILogger<ProductAppService>>();

            var service = new ProductAppService(
                productRepositoryMock.Object,
                inventoryRepositoryMock.Object,
                publishEndpointMock.Object,
                loggerMock.Object
            );

            var dto = new CreateProductDto("Test Product", "Description", 199.99m, null, 10);

            // Act
            var result = await service.CreateAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Test Product", result.Name);
            Assert.Equal(199.99m, result.Price);

            productRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
            inventoryRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Inventory>()), Times.Once);
            productRepositoryMock.Verify(r => r.SaveChangesAsync(), Times.Once);

            publishEndpointMock.Verify(p => p.Publish(It.IsAny<ProductCreatedEvent>(), default), Times.Once);
        }
    }
}
