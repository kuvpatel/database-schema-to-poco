
using System.ComponentModel.DataAnnotations;

namespace Schema_to_POCO.Application.DTOs.Product
{
    public class ProductRequest
    {
        [Required]
        [MaxLength(100)]
        public string ProductName { get; set; } = string.Empty;

        [Required]
        public int CategoryId { get; set; }

        [Range(0.01, 100000)]
        public decimal Price { get; set; }

        [Required]
        public int StockQty { get; set; }

        public string Image { get; set; }
    }
}
