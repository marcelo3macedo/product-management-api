using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using ProductManagement.Infrastructure.Data;
using ProductManagement.Domain.Entities;
using System;
using System.Threading.Tasks;
using Xunit;

namespace ProductManagement.Tests.Infrastructure.Data
{
    public class BusinessLogicTests : IDisposable
    {
        private readonly SqliteConnection _connection;
        private readonly DbContextOptions<AppDbContext> _contextOptions;

        public BusinessLogicTests()
        {
            _connection = new SqliteConnection("Filename=:memory:");
            _connection.Open();

            _contextOptions = new DbContextOptionsBuilder<AppDbContext>()
                .UseSqlite(_connection)
                .Options;

            using var context = new AppDbContext(_contextOptions);
            context.Database.EnsureCreated();
        }

        public void Dispose()
        {
            _connection.Dispose();
        }

        [Fact]
        public async Task CategoryDeletion_ShouldSetProductCategoryIdToNull()
        {
            // Arrange
            using var context = new AppDbContext(_contextOptions);
            var category = new Category(Guid.NewGuid(), "Category 1", "Description");
            var product = new Product(Guid.NewGuid(), "Product 1", "Description", 10.00m, category.Id);
            
            context.Categories.Add(category);
            context.Products.Add(product);
            await context.SaveChangesAsync();

            // Act
            context.Categories.Remove(category);
            await context.SaveChangesAsync();

            // Assert
            var productFromDb = await context.Products.FindAsync(product.Id);
            Assert.NotNull(productFromDb);
            Assert.Null(productFromDb.CategoryId);
        }

        [Fact]
        public async Task ProductDeletion_ShouldCascadeDeleteInventoryAndStockMovements()
        {
            // Arrange
            using var context = new AppDbContext(_contextOptions);
            var product = new Product(Guid.NewGuid(), "Product 1", "Description", 10.00m, null);
            var inventory = new Inventory(Guid.NewGuid(), product.Id, 5, 0);
            var movement = new StockMovement(Guid.NewGuid(), product.Id, 5, "Input", "Initial stock");

            context.Products.Add(product);
            context.Inventories.Add(inventory);
            context.StockMovements.Add(movement);
            await context.SaveChangesAsync();

            // Act
            context.Products.Remove(product);
            await context.SaveChangesAsync();

            // Assert
            var inventoryFromDb = await context.Inventories.FindAsync(inventory.Id);
            var movementFromDb = await context.StockMovements.FindAsync(movement.Id);
            Assert.Null(inventoryFromDb);
            Assert.Null(movementFromDb);
        }
    }
}
