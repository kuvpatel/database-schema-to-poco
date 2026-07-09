using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int productId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Product>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int productId, CancellationToken cancellationToken = default);
    }
}