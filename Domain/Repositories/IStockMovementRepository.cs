using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Repositories
{
    public interface IStockMovementRepository : IRepository<StockMovement>
    {
        Task<List<StockMovement>> ListAsync(Guid? productId, string? type, int page, int pageSize);
        Task<int> CountAsync(Guid? productId, string? type);
        Task<List<StockMovement>> GetRecentAsync(int count);
    }
}
