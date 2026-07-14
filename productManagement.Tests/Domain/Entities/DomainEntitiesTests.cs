using Xunit;
using ProductManagement.Domain.Entities;
using System;

namespace ProductManagement.Tests.Domain.Entities
{
    public class DomainEntitiesTests
    {
        [Fact]
        public void Category_Constructor_WithValidData_ShouldInitializeCorrectly()
        {
            var id = Guid.NewGuid();
            var category = new Category(id, "Hardware", "Computer hardware components");

            Assert.Equal(id, category.Id);
            Assert.Equal("Hardware", category.Name);
            Assert.Equal("Computer hardware components", category.Description);
        }

        [Fact]
        public void Category_Constructor_WithEmptyName_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Category(Guid.NewGuid(), "", "Description"));
            Assert.Throws<ArgumentException>(() => new Category(Guid.NewGuid(), "   ", "Description"));
        }

        [Fact]
        public void Product_Constructor_WithValidData_ShouldInitializeCorrectly()
        {
            var id = Guid.NewGuid();
            var categoryId = Guid.NewGuid();
            var product = new Product(id, "AMD Ryzen 7", "8-Core Processor", 1899.99m, categoryId);

            Assert.Equal(id, product.Id);
            Assert.Equal("AMD Ryzen 7", product.Name);
            Assert.Equal("8-Core Processor", product.Description);
            Assert.Equal(1899.99m, product.Price);
            Assert.Equal(categoryId, product.CategoryId);
        }

        [Fact]
        public void Product_Constructor_WithNegativePrice_ShouldThrowArgumentException()
        {
            Assert.Throws<ArgumentException>(() => new Product(Guid.NewGuid(), "Product", "Desc", -10.00m, null));
        }

        [Fact]
        public void Inventory_AddStock_ShouldIncreaseQuantity()
        {
            var inventory = new Inventory(Guid.NewGuid(), Guid.NewGuid(), 10, 5);
            inventory.AddStock(20);
            Assert.Equal(30, inventory.Quantity);
        }

        [Fact]
        public void Inventory_RemoveStock_WithInsufficientStock_ShouldThrowInvalidOperationException()
        {
            var inventory = new Inventory(Guid.NewGuid(), Guid.NewGuid(), 10, 5);
            Assert.Throws<InvalidOperationException>(() => inventory.RemoveStock(15));
        }
    }
}
