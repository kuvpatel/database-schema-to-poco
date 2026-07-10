

using Schema_to_POCO.Application.DTOs.Category;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface ICategoryService
    {
        Task<IReadOnlyList<CategoryResponse>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<CategoryResponse> GetByIdAsync(int categoryId, CancellationToken cancellationToken = default);

        Task<CategoryResponse> CreateAsync(CategoryRequest request, CancellationToken cancellationToken = default);

        Task UpdateAsync(int categoryId, CategoryRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int categoryId, CancellationToken cancellationToken = default);
    }
}
