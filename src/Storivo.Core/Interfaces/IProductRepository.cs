using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Storivo.Core.Entities;

namespace Storivo.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(Guid id);
        Task<Product?> GetBySKUAsync(string sku);
        Task AddAsync(Product product);
        void Update(Product product);
        void Delete(Product product);
        Task<bool> SaveChangesAsync();
    }
}