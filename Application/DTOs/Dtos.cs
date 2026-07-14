using System;
using System.Collections.Generic;

namespace ProductManagement.Application.DTOs
{
    public record CreateProductDto(string Name, string? Description, decimal Price, Guid? CategoryId, int? MinStockLevel);
    public record UpdateProductDto(string Name, string? Description, decimal Price, Guid? CategoryId);
    public record ProductResponseDto(Guid Id, string Name, string Description, decimal Price, Guid? CategoryId, string? CategoryName, int StockQuantity, int MinStockLevel, DateTime CreatedAt);

    public record CreateCategoryDto(string Name, string? Description);
    public record UpdateCategoryDto(string Name, string? Description);

    public record CreateStockMovementDto(Guid ProductId, int Quantity, string Type, string? Reason);
    public record UpdateInventoryDto(int MinStockLevel);

    public record StockMovementDetailDto(Guid Id, string ProductName, int Quantity, string Type, string Reason, DateTime CreatedAt);
    public record DashboardDto(int TotalProducts, int TotalCategories, int TotalStockQuantity, decimal TotalStockValue, int LowStockProductsCount, List<StockMovementDetailDto> RecentMovements);

    public record InventoryResponseDto(Guid Id, Guid ProductId, string ProductName, decimal ProductPrice, int Quantity, int MinStockLevel, DateTime UpdatedAt, bool IsLowStock);

    public record PaginatedList<T>(List<T> Items, int Page, int PageSize, int TotalCount, int TotalPages);
}
