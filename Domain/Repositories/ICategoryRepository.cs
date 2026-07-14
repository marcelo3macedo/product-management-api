using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ProductManagement.Domain.Entities;

namespace ProductManagement.Domain.Repositories
{
    public interface ICategoryRepository : IRepository<Category>
    {
        Task<List<Category>> ListAsync(string? searchTerm, int page, int pageSize);
        Task<int> CountAsync(string? searchTerm);
    }
}
