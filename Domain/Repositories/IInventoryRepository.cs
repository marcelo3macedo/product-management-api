using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Repositories
{
    public interface IInventoryRepository : IRepository<Inventory>
    {
        Task<Inventory?> GetByProductIdAsync(Guid productId);
        Task<List<Inventory>> ListAsync(string? searchTerm, bool? isLowStock, int page, int pageSize);
        Task<int> CountAsync(string? searchTerm, bool? isLowStock);
    }
}
