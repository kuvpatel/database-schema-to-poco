using System;
using System.Collections.Generic;
using System.Linq;

namespace Schema_to_POCO.Application.DTOs.Orders
{
    public class OrderResponse
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public string CustomerName { get; set; } = string.Empty;

        public DateTime OrderDate { get; set; }

        public decimal TotalAmount { get; set; }

        public List<OrderItemResponse> Items { get; set; } = new();
    }
}
