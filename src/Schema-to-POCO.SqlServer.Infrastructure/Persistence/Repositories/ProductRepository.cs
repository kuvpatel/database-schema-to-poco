

using Microsoft.EntityFrameworkCore;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.SqlServer.Domain.Data;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.SqlServer.Infrastructure.Persistence.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly dbContext _context;

        public ProductRepository(dbContext context)
        {
            _context = context;
        }

        public async Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    p => p.ProductId == productId,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .AsNoTracking()
                .OrderBy(p => p.ProductName)
                .ToListAsync(cancellationToken);
        }

        public async Task<bool> ExistsAsync(int productId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .AnyAsync(
                    p => p.ProductId == productId,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Products
                .Include(p => p.Category)
                .Where(p => p.CategoryId == categoryId)
                .OrderBy(p => p.ProductName)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }
    }
}
