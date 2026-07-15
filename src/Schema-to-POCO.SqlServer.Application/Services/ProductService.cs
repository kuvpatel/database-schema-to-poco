
using Schema_to_POCO.Application.DTOs.Product;
using Schema_to_POCO.Application.Exceptions;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Application.Mapper;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly ICategoryRepository _categoryRepository;

        public ProductService(
            IProductRepository productRepository,
            ICategoryRepository categoryRepository)
        {
            _productRepository = productRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var products = await _productRepository.GetAllAsync(cancellationToken);

            return products
                .Select(ProductMapper.Map)
                .ToList();
        }

        public async Task<ProductResponse> GetByIdAsync(int productId, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdAsync(
                productId,
                cancellationToken);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), productId);
            }

            return ProductMapper.Map(product);
        }

        public async Task<IReadOnlyList<ProductResponse>> GetByCategoryAsync(int categoryId, CancellationToken cancellationToken = default)
        {
            if (!await _categoryRepository.ExistsAsync(
                    categoryId,
                    cancellationToken))
            {
                throw new NotFoundException(nameof(Category), categoryId);
            }

            var products = await _productRepository.GetByCategoryAsync(
                categoryId,
                cancellationToken);

            return products
                .Select(ProductMapper.Map)
                .ToList();
        }

        public async Task<ProductResponse> CreateAsync(ProductRequest request, CancellationToken cancellationToken = default)
        {
            if (!await _categoryRepository.ExistsAsync(
                    request.CategoryId,
                    cancellationToken))
            {
                throw new NotFoundException(
                    nameof(Category),
                    request.CategoryId);
            }

            if (await _productRepository.NameExistsAsync(
                    request.ProductName,
                    cancellationToken))
            {
                throw new ConflictException(
                    $"Product '{request.ProductName}' already exists.");
            }

            var product = ProductMapper.Map(request);

            product = await _productRepository.CreateAsync(
                product,
                cancellationToken);

            return ProductMapper.Map(product);
        }

        public async Task UpdateAsync(int productId, ProductRequest request, CancellationToken cancellationToken = default)
        {
            var product = await _productRepository.GetByIdForUpdateAsync(
                productId,
                cancellationToken);

            if (product == null)
            {
                throw new NotFoundException(nameof(Product), productId);
            }

            if (!await _categoryRepository.ExistsAsync(
                    request.CategoryId,
                    cancellationToken))
            {
                throw new NotFoundException(
                    nameof(Category),
                    request.CategoryId);
            }

            if (!string.Equals(
                    product.ProductName,
                    request.ProductName,
                    StringComparison.OrdinalIgnoreCase))
            {
                if (await _productRepository.NameExistsAsync(
                        request.ProductName,
                        cancellationToken))
                {
                    throw new ConflictException(
                        $"Product '{request.ProductName}' already exists.");
                }
            }

            product.ProductName = request.ProductName;
            product.Price = request.Price;
            product.CategoryId = request.CategoryId;
            product.StockQty = request.StockQty;
            product.Image = request.Image;

            await _productRepository.UpdateAsync(product, cancellationToken);
        }

        public async Task DeleteAsync(int productId, CancellationToken cancellationToken = default)
        {
            if (!await _productRepository.ExistsAsync(
                    productId,
                    cancellationToken))
            {
                throw new NotFoundException(
                    nameof(Product),
                    productId);
            }

            await _productRepository.DeleteAsync(
                productId,
                cancellationToken);
        }
        
    }
}
