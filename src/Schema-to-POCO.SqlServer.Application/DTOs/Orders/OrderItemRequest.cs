using System.ComponentModel.DataAnnotations;

namespace Schema_to_POCO.Application.DTOs.Orders
{
    public class OrderItemRequest
    {
        [Required]
        public int ProductId { get; set; }

        [Range(1, 999)]
        public int Quantity { get; set; }
    }
}
