using Schema_to_POCO.Application.DTOs.Product;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Mapper
{
    public static class ProductMapper
    {
        public static ProductResponse Map(Product product)
        {
            return new ProductResponse
            {
                ProductId = product.ProductId,
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
                CategoryName = product.Category?.CategoryName ?? string.Empty,
                Price = product.Price,
                Image = product.Image,
                StockQty = product.StockQty 

            };
        }

        public static Product Map(ProductRequest product)
        {
            return new Product
            {
                ProductName = product.ProductName,
                CategoryId = product.CategoryId,
                Price = product.Price,
                Image = product.Image,
                StockQty = product.StockQty
            };
        }
    }
}
