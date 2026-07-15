using Schema_to_POCO.Application.DTOs.Orders;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.SqlServer.Application.Mapper
{
    public class OrderMapper
    {
        public static OrderResponse Map(Order order)
        {
            var orderResponse = new OrderResponse
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                CustomerName = order.Customer.FirstName + " " + order.Customer.LastName ,
                OrderDate = order.OrderDate,
                TotalAmount = order.TotalAmount,
                Items = order.OrderItems.Select(i => new OrderItemResponse
                { 
                    OrderItemId = i.OrderItemId,
                    ProductId = i.ProductId,
                    ProductName = i.Product?.ProductName ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    LineTotal = i.LineTotal
                }).ToList()
            };

            return orderResponse;
        }

        public static IReadOnlyList<OrderResponse> Map(IReadOnlyList<Order> orders)
        {
            var ordersResponse = new List<OrderResponse>();

            foreach (var order in orders)
            {
                var orderResponse = new OrderResponse
                {
                    CustomerId = order.CustomerId,
                    CustomerName = order.Customer?.FirstName + " " + order.Customer?.LastName,
                    OrderDate = order.OrderDate,
                    TotalAmount = order.TotalAmount,
                    OrderId = order.OrderId,
                    Items = order.OrderItems.Select(item => new OrderItemResponse
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        LineTotal = item.LineTotal,
                        ProductName = item.Product?.ProductName ?? string.Empty,
                    }).ToList()
                };
                ordersResponse.Add(orderResponse);
            }

            return ordersResponse;
        }
    }
}
