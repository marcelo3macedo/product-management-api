using Xunit;
using FluentValidation;
using ProductManagement.Application.Validators;
using ProductManagement.Application.DTOs;

namespace ProductManagement.Tests.Application.Validators
{
    public class ValidatorsTests
    {
        private readonly CreateProductDtoValidator _productValidator;
        private readonly CreateCategoryDtoValidator _categoryValidator;
        private readonly CreateStockMovementDtoValidator _stockMovementValidator;

        public ValidatorsTests()
        {
            _productValidator = new CreateProductDtoValidator();
            _categoryValidator = new CreateCategoryDtoValidator();
            _stockMovementValidator = new CreateStockMovementDtoValidator();
        }

        [Fact]
        public void CreateProductDto_WithValidData_ShouldBeValid()
        {
            var dto = new CreateProductDto("Test Product", "Description", 10.50m, null, 5);
            var result = _productValidator.Validate(dto);
            Assert.True(result.IsValid);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        [InlineData(null)]
        public void CreateProductDto_WithInvalidName_ShouldFail(string? invalidName)
        {
            var dto = new CreateProductDto(invalidName!, "Description", 10.50m, null, 5);
            var result = _productValidator.Validate(dto);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Name));
        }

        [Fact]
        public void CreateProductDto_WithNegativePrice_ShouldFail()
        {
            var dto = new CreateProductDto("Product", "Description", -1.00m, null, 5);
            var result = _productValidator.Validate(dto);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Price));
        }

        [Fact]
        public void CreateCategoryDto_WithValidData_ShouldBeValid()
        {
            var dto = new CreateCategoryDto("Electronics", "Tech accessories");
            var result = _categoryValidator.Validate(dto);
            Assert.True(result.IsValid);
        }

        [Fact]
        public void CreateCategoryDto_WithEmptyName_ShouldFail()
        {
            var dto = new CreateCategoryDto("", "Tech accessories");
            var result = _categoryValidator.Validate(dto);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Name));
        }

        [Fact]
        public void CreateStockMovementDto_WithValidData_ShouldBeValid()
        {
            var dto = new CreateStockMovementDto(System.Guid.NewGuid(), 10, "Input", "Supplier buy");
            var result = _stockMovementValidator.Validate(dto);
            Assert.True(result.IsValid);
        }

        [Fact]
        public void CreateStockMovementDto_WithZeroQuantity_ShouldFail()
        {
            var dto = new CreateStockMovementDto(System.Guid.NewGuid(), 0, "Input", "Supplier buy");
            var result = _stockMovementValidator.Validate(dto);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Quantity));
        }

        [Fact]
        public void CreateStockMovementDto_WithInvalidType_ShouldFail()
        {
            var dto = new CreateStockMovementDto(System.Guid.NewGuid(), 10, "InvalidType", "Supplier buy");
            var result = _stockMovementValidator.Validate(dto);
            Assert.False(result.IsValid);
            Assert.Contains(result.Errors, e => e.PropertyName == nameof(dto.Type));
        }
    }
}
