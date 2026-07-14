using FluentValidation;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using ProductManagement.Application.DTOs;
using ProductManagement.Application.Services;
using System;
using System.Threading.Tasks;

namespace ProductManagement.API.Endpoints
{
    public static class Endpoints
    {
        public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/categories").WithOpenApi();

            group.MapGet("/", async (CategoryAppService service, string? searchTerm, int page = 1, int pageSize = 10) =>
            {
                var result = await service.ListAsync(searchTerm, page, pageSize);
                return Results.Ok(result);
            }).WithName("GetCategories");

            group.MapGet("/{id:guid}", async (Guid id, CategoryAppService service) =>
            {
                var category = await service.GetByIdAsync(id);
                return category is not null ? Results.Ok(category) : Results.NotFound();
            }).WithName("GetCategoryById");

            group.MapPost("/", async (CreateCategoryDto dto, CategoryAppService service, IValidator<CreateCategoryDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                var category = await service.CreateAsync(dto);
                return Results.Created($"/categories/{category.Id}", category);
            }).WithName("CreateCategory");

            group.MapPut("/{id:guid}", async (Guid id, UpdateCategoryDto dto, CategoryAppService service, IValidator<UpdateCategoryDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                var category = await service.UpdateAsync(id, dto);
                return category is not null ? Results.Ok(category) : Results.NotFound();
            }).WithName("UpdateCategory");

            group.MapDelete("/{id:guid}", async (Guid id, CategoryAppService service) =>
            {
                var deleted = await service.DeleteAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }).WithName("DeleteCategory");
        }

        public static void MapProductEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/products").WithOpenApi();

            group.MapGet("/", async (
                ProductAppService service,
                string? searchTerm,
                Guid? categoryId,
                string? sortBy,
                string? sortOrder,
                int page = 1,
                int pageSize = 10) =>
            {
                var result = await service.ListAsync(searchTerm, categoryId, sortBy, sortOrder, page, pageSize);
                return Results.Ok(result);
            }).WithName("GetProducts");

            group.MapGet("/{id:guid}", async (Guid id, ProductAppService service) =>
            {
                var product = await service.GetByIdAsync(id);
                return product is not null ? Results.Ok(product) : Results.NotFound();
            }).WithName("GetProductById");

            group.MapPost("/", async (CreateProductDto dto, ProductAppService service, IValidator<CreateProductDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                try
                {
                    var product = await service.CreateAsync(dto);
                    return Results.Created($"/products/{product.Id}", product);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).WithName("CreateProduct");

            group.MapPut("/{id:guid}", async (Guid id, UpdateProductDto dto, ProductAppService service, IValidator<UpdateProductDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                try
                {
                    var product = await service.UpdateAsync(id, dto);
                    return product is not null ? Results.Ok(product) : Results.NotFound();
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).WithName("UpdateProduct");

            group.MapDelete("/{id:guid}", async (Guid id, ProductAppService service) =>
            {
                var deleted = await service.DeleteAsync(id);
                return deleted ? Results.NoContent() : Results.NotFound();
            }).WithName("DeleteProduct");
        }

        public static void MapInventoryEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/inventory").WithOpenApi();

            group.MapGet("/", async (InventoryAppService service, string? searchTerm, bool? isLowStock, int page = 1, int pageSize = 10) =>
            {
                var result = await service.ListAsync(searchTerm, isLowStock, page, pageSize);
                return Results.Ok(result);
            }).WithName("GetInventory");

            group.MapGet("/{productId:guid}", async (Guid productId, InventoryAppService service) =>
            {
                var inventory = await service.GetByProductIdAsync(productId);
                return inventory is not null ? Results.Ok(inventory) : Results.NotFound();
            }).WithName("GetInventoryByProductId");

            group.MapPut("/{productId:guid}", async (Guid productId, UpdateInventoryDto dto, InventoryAppService service, IValidator<UpdateInventoryDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                var inventory = await service.UpdateMinStockLevelAsync(productId, dto);
                return inventory is not null ? Results.Ok(inventory) : Results.NotFound();
            }).WithName("UpdateInventory");
        }

        public static void MapStockMovementEndpoints(this IEndpointRouteBuilder app)
        {
            var group = app.MapGroup("/stock-movements").WithOpenApi();

            group.MapGet("/", async (StockMovementAppService service, Guid? productId, string? type, int page = 1, int pageSize = 10) =>
            {
                var result = await service.ListAsync(productId, type, page, pageSize);
                return Results.Ok(result);
            }).WithName("GetStockMovements");

            group.MapPost("/", async (CreateStockMovementDto dto, StockMovementAppService service, IValidator<CreateStockMovementDto> validator) =>
            {
                var validationResult = await validator.ValidateAsync(dto);
                if (!validationResult.IsValid)
                {
                    throw new FluentValidation.ValidationException(validationResult.Errors);
                }

                try
                {
                    var movement = await service.CreateAsync(dto);
                    return Results.Created($"/stock-movements/{movement.Id}", movement);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(ex.Message);
                }
            }).WithName("CreateStockMovement");
        }

        public static void MapDashboardEndpoints(this IEndpointRouteBuilder app)
        {
            app.MapGet("/dashboard", async (DashboardAppService service) =>
            {
                var dashboard = await service.GetDashboardAsync();
                return Results.Ok(dashboard);
            })
            .WithName("GetDashboard")
            .WithOpenApi();
        }
    }
}
