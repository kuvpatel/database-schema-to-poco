using Schema_to_POCO.SqlServer.Domain.Entities;


namespace Schema_to_POCO.Application.Interfaces
{
    public interface ICategoryRepository
    {
        Task<IReadOnlyList<Category>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<Category?> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<Category> CreateAsync(Category category, CancellationToken cancellationToken = default);

        Task UpdateAsync(Category category, CancellationToken cancellationToken = default);

        Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<bool> NameExistsAsync(string categoryName, CancellationToken cancellationToken = default);

    }
}
