using MassTransit;
using Microsoft.Extensions.Logging;
using ProductManagement.Application.DTOs;
using ProductManagement.Domain.Entities;
using ProductManagement.Domain.Repositories;
using ProductManagement.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductManagement.Application.Services
{
    public class CategoryAppService
    {
        private readonly ICategoryRepository _repository;
        private readonly ILogger<CategoryAppService> _logger;

        public CategoryAppService(ICategoryRepository repository, ILogger<CategoryAppService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<PaginatedList<Category>> ListAsync(string? searchTerm, int page, int pageSize)
        {
            _logger.LogInformation("Listing categories. Filters - SearchTerm: {SearchTerm}, Page: {Page}, PageSize: {PageSize}", searchTerm, page, pageSize);
            var items = await _repository.ListAsync(searchTerm, page, pageSize);
            var totalCount = await _repository.CountAsync(searchTerm);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
            return new PaginatedList<Category>(items, page, pageSize, totalCount, totalPages);
        }

        public async Task<Category?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Getting category by ID: {CategoryId}", id);
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Category> CreateAsync(CreateCategoryDto dto)
        {
            _logger.LogInformation("Creating Category with name: {CategoryName}", dto.Name);
            var category = new Category(Guid.NewGuid(), dto.Name, dto.Description ?? string.Empty);
            await _repository.AddAsync(category);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Successfully created Category with ID: {CategoryId}", category.Id);
            return category;
        }

        public async Task<Category?> UpdateAsync(Guid id, UpdateCategoryDto dto)
        {
            _logger.LogInformation("Updating Category ID: {CategoryId}", id);
            var category = await _repository.GetByIdAsync(id);
            if (category == null) return null;

            category.Update(dto.Name, dto.Description ?? string.Empty);
            _repository.Update(category);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Successfully updated Category ID: {CategoryId}", id);
            return category;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("Deleting Category ID: {CategoryId}", id);
            var category = await _repository.GetByIdAsync(id);
            if (category == null) return false;

            _repository.Delete(category);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Successfully deleted Category ID: {CategoryId}", id);
            return true;
        }
    }

    public class ProductAppService
    {
        private readonly IProductRepository _repository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<ProductAppService> _logger;

        public ProductAppService(
            IProductRepository repository, 
            IInventoryRepository inventoryRepository,
            IPublishEndpoint publishEndpoint, 
            ILogger<ProductAppService> logger)
        {
            _repository = repository;
            _inventoryRepository = inventoryRepository;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task<PaginatedList<ProductResponseDto>> ListAsync(
            string? searchTerm, Guid? categoryId, string? sortBy, string? sortOrder, int page, int pageSize)
        {
            _logger.LogInformation("Listing products. Filters - SearchTerm: {SearchTerm}, CategoryId: {CategoryId}, SortBy: {SortBy}, SortOrder: {SortOrder}, Page: {Page}, PageSize: {PageSize}",
                searchTerm, categoryId, sortBy, sortOrder, page, pageSize);

            var items = await _repository.ListAsync(searchTerm, categoryId, sortBy, sortOrder, page, pageSize);
            var totalCount = await _repository.CountAsync(searchTerm, categoryId);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var dtos = new List<ProductResponseDto>();
            foreach (var p in items)
            {
                var inv = await _inventoryRepository.GetByProductIdAsync(p.Id);
                dtos.Add(new ProductResponseDto(
                    p.Id,
                    p.Name,
                    p.Description,
                    p.Price,
                    p.CategoryId,
                    p.Category?.Name,
                    inv?.Quantity ?? 0,
                    inv?.MinStockLevel ?? 0,
                    p.CreatedAt
                ));
            }

            return new PaginatedList<ProductResponseDto>(dtos, page, pageSize, totalCount, totalPages);
        }

        public async Task<ProductResponseDto?> GetByIdAsync(Guid id)
        {
            _logger.LogInformation("Getting Product ID: {ProductId}", id);
            var p = await _repository.GetWithCategoryAsync(id);
            if (p == null) return null;

            var inv = await _inventoryRepository.GetByProductIdAsync(p.Id);
            return new ProductResponseDto(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.CategoryId,
                p.Category?.Name,
                inv?.Quantity ?? 0,
                inv?.MinStockLevel ?? 0,
                p.CreatedAt
            );
        }

        public async Task<ProductResponseDto> CreateAsync(CreateProductDto dto)
        {
            _logger.LogInformation("Creating Product: {ProductName}", dto.Name);

            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId.Value);
                if (!categoryExists)
                {
                    throw new ArgumentException("Invalid CategoryId. Category does not exist.");
                }
            }

            var product = new Product(Guid.NewGuid(), dto.Name, dto.Description ?? string.Empty, dto.Price, dto.CategoryId);
            var inventory = new Inventory(Guid.NewGuid(), product.Id, 0, dto.MinStockLevel ?? 0);

            await _repository.AddAsync(product);
            await _inventoryRepository.AddAsync(inventory);
            await _repository.SaveChangesAsync(); // Shared context SaveChanges

            await _publishEndpoint.Publish(new ProductCreatedEvent(product.Id, product.Name, product.Price));

            _logger.LogInformation("Successfully created Product with ID: {ProductId}", product.Id);
            return new ProductResponseDto(
                product.Id,
                product.Name,
                product.Description,
                product.Price,
                product.CategoryId,
                null,
                inventory.Quantity,
                inventory.MinStockLevel,
                product.CreatedAt
            );
        }

        public async Task<Product?> UpdateAsync(Guid id, UpdateProductDto dto)
        {
            _logger.LogInformation("Updating Product ID: {ProductId}", id);

            var product = await _repository.GetByIdAsync(id);
            if (product == null) return null;

            if (dto.CategoryId.HasValue)
            {
                var categoryExists = await _repository.CategoryExistsAsync(dto.CategoryId.Value);
                if (!categoryExists)
                {
                    throw new ArgumentException("Invalid CategoryId. Category does not exist.");
                }
            }

            product.Update(dto.Name, dto.Description ?? string.Empty, dto.Price, dto.CategoryId);
            _repository.Update(product);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Successfully updated Product ID: {ProductId}", id);
            return product;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            _logger.LogInformation("Deleting Product ID: {ProductId}", id);
            var product = await _repository.GetByIdAsync(id);
            if (product == null) return false;

            _repository.Delete(product);
            await _repository.SaveChangesAsync();
            _logger.LogInformation("Successfully deleted Product ID: {ProductId}", id);
            return true;
        }
    }

    public class InventoryAppService
    {
        private readonly IInventoryRepository _repository;
        private readonly ILogger<InventoryAppService> _logger;

        public InventoryAppService(IInventoryRepository repository, ILogger<InventoryAppService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public async Task<PaginatedList<InventoryResponseDto>> ListAsync(string? searchTerm, bool? isLowStock, int page, int pageSize)
        {
            _logger.LogInformation("Listing inventory. Filters - SearchTerm: {SearchTerm}, IsLowStock: {IsLowStock}, Page: {Page}, PageSize: {PageSize}",
                searchTerm, isLowStock, page, pageSize);

            var items = await _repository.ListAsync(searchTerm, isLowStock, page, pageSize);
            var totalCount = await _repository.CountAsync(searchTerm, isLowStock);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var dtos = items.Select(i => new InventoryResponseDto(
                i.Id,
                i.ProductId,
                i.Product?.Name ?? "Unknown Product",
                i.Product?.Price ?? 0,
                i.Quantity,
                i.MinStockLevel,
                i.UpdatedAt,
                i.Quantity <= i.MinStockLevel
            )).ToList();

            return new PaginatedList<InventoryResponseDto>(dtos, page, pageSize, totalCount, totalPages);
        }

        public async Task<InventoryResponseDto?> GetByProductIdAsync(Guid productId)
        {
            _logger.LogInformation("Getting Inventory for Product ID: {ProductId}", productId);
            var inventory = await _repository.GetByProductIdAsync(productId);
            if (inventory == null) return null;

            return new InventoryResponseDto(
                inventory.Id,
                inventory.ProductId,
                inventory.Product?.Name ?? "Unknown Product",
                inventory.Product?.Price ?? 0,
                inventory.Quantity,
                inventory.MinStockLevel,
                inventory.UpdatedAt,
                inventory.Quantity <= inventory.MinStockLevel
            );
        }

        public async Task<Inventory?> UpdateMinStockLevelAsync(Guid productId, UpdateInventoryDto dto)
        {
            _logger.LogInformation("Updating Inventory min stock level for Product ID: {ProductId}", productId);
            var inventory = await _repository.GetByProductIdAsync(productId);
            if (inventory == null) return null;

            inventory.UpdateMinStockLevel(dto.MinStockLevel);
            _repository.Update(inventory);
            await _repository.SaveChangesAsync();

            _logger.LogInformation("Successfully updated Inventory min stock level for Product ID: {ProductId}", productId);
            return inventory;
        }
    }

    public class StockMovementAppService
    {
        private readonly IStockMovementRepository _repository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IProductRepository _productRepository;
        private readonly IPublishEndpoint _publishEndpoint;
        private readonly ILogger<StockMovementAppService> _logger;

        public StockMovementAppService(
            IStockMovementRepository repository,
            IInventoryRepository inventoryRepository,
            IProductRepository productRepository,
            IPublishEndpoint publishEndpoint,
            ILogger<StockMovementAppService> logger)
        {
            _repository = repository;
            _inventoryRepository = inventoryRepository;
            _productRepository = productRepository;
            _publishEndpoint = publishEndpoint;
            _logger = logger;
        }

        public async Task<PaginatedList<StockMovementDetailDto>> ListAsync(Guid? productId, string? type, int page, int pageSize)
        {
            _logger.LogInformation("Listing stock movements. Filters - ProductId: {ProductId}, Type: {Type}, Page: {Page}, PageSize: {PageSize}", productId, type, page, pageSize);
            var items = await _repository.ListAsync(productId, type, page, pageSize);
            var totalCount = await _repository.CountAsync(productId, type);
            var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

            var dtos = items.Select(s => new StockMovementDetailDto(
                s.Id,
                s.Product?.Name ?? "Unknown Product",
                s.Quantity,
                s.Type,
                s.Reason,
                s.CreatedAt
            )).ToList();

            return new PaginatedList<StockMovementDetailDto>(dtos, page, pageSize, totalCount, totalPages);
        }

        public async Task<StockMovement> CreateAsync(CreateStockMovementDto dto)
        {
            _logger.LogInformation("Creating Stock Movement of type '{Type}' for Product ID: {ProductId}", dto.Type, dto.ProductId);

            var product = await _productRepository.GetByIdAsync(dto.ProductId);
            if (product == null)
            {
                throw new ArgumentException("Product does not exist.");
            }

            var inventory = await _inventoryRepository.GetByProductIdAsync(dto.ProductId);
            if (inventory == null)
            {
                inventory = new Inventory(Guid.NewGuid(), dto.ProductId, 0, 0);
                await _inventoryRepository.AddAsync(inventory);
            }

            // Apply domain logic: update inventory quantity via invariants
            if (dto.Type == "Input")
            {
                inventory.AddStock(dto.Quantity);
            }
            else
            {
                inventory.RemoveStock(dto.Quantity);
            }

            var movement = new StockMovement(
                Guid.NewGuid(), 
                dto.ProductId, 
                dto.Quantity, 
                dto.Type, 
                dto.Reason ?? (dto.Type == "Input" ? "Adjustment Input" : "Adjustment Output")
            );

            _inventoryRepository.Update(inventory);
            await _repository.AddAsync(movement);
            await _repository.SaveChangesAsync();

            // Publish integration event
            await _publishEndpoint.Publish(new StockMovementCreatedEvent(
                movement.Id,
                movement.ProductId,
                movement.Quantity,
                movement.Type,
                movement.Reason,
                movement.CreatedAt
            ));

            _logger.LogInformation("Successfully registered Stock Movement ID: {MovementId}. New Quantity: {NewQuantity}", movement.Id, inventory.Quantity);
            return movement;
        }
    }

    public class DashboardAppService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IInventoryRepository _inventoryRepository;
        private readonly IStockMovementRepository _stockMovementRepository;

        public DashboardAppService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository,
            IInventoryRepository inventoryRepository,
            IStockMovementRepository stockMovementRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
            _inventoryRepository = inventoryRepository;
            _stockMovementRepository = stockMovementRepository;
        }

        public async Task<DashboardDto> GetDashboardAsync()
        {
            var totalProducts = await _productRepository.CountAsync(null, null);
            var totalCategories = await _categoryRepository.CountAsync(null);

            var page = 1;
            var pageSize = 1000;
            var inventories = await _inventoryRepository.ListAsync(null, null, page, pageSize);
            var totalStockQuantity = inventories.Sum(i => i.Quantity);
            
            decimal totalStockValue = 0;
            foreach (var inv in inventories)
            {
                var product = await _productRepository.GetByIdAsync(inv.ProductId);
                if (product != null)
                {
                    totalStockValue += inv.Quantity * product.Price;
                }
            }

            var lowStockProductsCount = inventories.Count(i => i.Quantity <= i.MinStockLevel);

            var recentMovementsEntities = await _stockMovementRepository.GetRecentAsync(5);
            var recentMovements = recentMovementsEntities.Select(s => new StockMovementDetailDto(
                s.Id,
                s.Product?.Name ?? "Unknown Product",
                s.Quantity,
                s.Type,
                s.Reason,
                s.CreatedAt
            )).ToList();

            return new DashboardDto(
                totalProducts,
                totalCategories,
                totalStockQuantity,
                totalStockValue,
                lowStockProductsCount,
                recentMovements
            );
        }
    }
}
