using System.ComponentModel.DataAnnotations;

namespace Schema_to_POCO.Application.DTOs.Orders
{
    public class OrderRequest
    {
        [Required]
        public int CustomerId { get; set; }

        [Required]
        public DateTime OrderDate { get; set; }

        [MinLength(1, ErrorMessage = "An order must contain at least one item.")]
        public List<OrderItemRequest> Items { get; set; } = new();
    }
}
