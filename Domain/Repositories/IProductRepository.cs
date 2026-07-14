using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Repositories
{
    public interface IProductRepository : IRepository<Product>
    {
        Task<List<Product>> ListAsync(string? searchTerm, Guid? categoryId, string? sortBy, string? sortOrder, int page, int pageSize);
        Task<int> CountAsync(string? searchTerm, Guid? categoryId);
        Task<Product?> GetWithCategoryAsync(Guid id);
        Task<bool> CategoryExistsAsync(Guid categoryId);
    }
}
