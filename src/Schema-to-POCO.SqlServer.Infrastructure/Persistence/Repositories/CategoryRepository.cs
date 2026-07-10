using Microsoft.EntityFrameworkCore;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.SqlServer.Domain.Data;
using Schema_to_POCO.SqlServer.Domain.Entities;


namespace Schema_to_POCO.SqlServer.Infrastructure.Persistence.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly dbContext _context;

        public CategoryRepository(dbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .OrderBy(c => c.CategoryName)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    c => c.CategoryId == categoryId,
                    cancellationToken);
        }

        public async Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(
                    c => c.CategoryId == categoryId,
                    cancellationToken);
        }

        public async Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default)
        {
            _context.Categories.Add(category);

            await _context.SaveChangesAsync(cancellationToken);

            return category;
        }

        public async Task UpdateAsync(Category category, CancellationToken cancellationToken = default)
        {
            _context.Categories.Update(category);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            var category = await _context.Categories.FindAsync(
                new object[] { categoryId },
                cancellationToken);

            if (category != null)
            {
                _context.Categories.Remove(category);
                await _context.SaveChangesAsync(cancellationToken);
            }
        }

        public async Task<bool> NameExistsAsync(string categoryName, CancellationToken cancellationToken = default)
        {
            return await _context.Categories
                .AnyAsync(c =>
                    c.CategoryName.ToLower() == categoryName.ToLower(),
                    cancellationToken);
        }
    }
}
