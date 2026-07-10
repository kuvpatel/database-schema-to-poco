using Schema_to_POCO.Application.DTOs.Product;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface IProductService
    {
        Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default);
        
        Task<ProductResponse> GetByIdAsync(int productId, CancellationToken cancellationToken = default);
        
        Task<IReadOnlyList<ProductResponse>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default);
        
        Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default);
     
        Task UpdateAsync(int productId, ProductRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int productId, CancellationToken cancellationToken = default);

    }
}
