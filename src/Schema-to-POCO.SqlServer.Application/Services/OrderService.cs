using Schema_to_POCO.Application.DTOs.Orders;
using Schema_to_POCO.Application.Exceptions;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.SqlServer.Application.Mapper;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.SqlServer.Application.Services
{
        
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;

        public OrderService(IOrderRepository orderRepository, IProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
        }

        public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            var  orders =  await _orderRepository.GetAllAsync(cancellationToken);

            var orderResponse = OrderMapper.Map(orders);

            return orderResponse;
        }

        public async Task<IReadOnlyList<OrderResponse>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default)
        {
            var orders = await _orderRepository.GetByCustomerAsync(customerId, cancellationToken);

            var orderResponse = OrderMapper.Map(orders);

            return orderResponse;
        }

        public async Task<OrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(orderId, cancellationToken);

            if (order == null)
            {
                throw new NotFoundException(nameof(Order), orderId);
            }

            var orderResponse = OrderMapper.Map(order);

            return orderResponse;
        }

        public async Task<OrderResponse> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default)
        {
            var order = new Order();

            await PopulateOrderAsync(order, request, cancellationToken);

            order = await _orderRepository.CreateAsync(order, cancellationToken);

            order = await _orderRepository.GetByIdAsync(
                order.OrderId,
                cancellationToken);
            
            var orderResponse = OrderMapper.Map(order);

            return orderResponse;
        }

        public async Task UpdateAsync(int id, OrderRequest request, CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(id, cancellationToken);

            if (order == null)
                throw new NotFoundException(nameof(Order), id);

            await PopulateOrderAsync(order, request, cancellationToken);

            await _orderRepository.UpdateAsync(order, cancellationToken);
        }

        public async Task DeleteAsync(int orderId, CancellationToken cancellationToken = default)
        {
            var existing = await _orderRepository.GetByIdAsync(orderId, cancellationToken);

            if (existing == null)
            {
                throw new NotFoundException(nameof(Order), orderId);
            }

            await _orderRepository.DeleteAsync(
                orderId,
                cancellationToken);
        }

        private async Task PopulateOrderAsync(Order order, OrderRequest request, CancellationToken cancellationToken)
        {
            order.CustomerId = request.CustomerId;
            order.OrderDate = request.OrderDate;

            order.OrderItems.Clear();

            decimal total = 0;

            foreach (var requestItem in request.Items)
            {
                var product = await _productRepository.GetByIdAsync(
                    requestItem.ProductId,
                    cancellationToken);

                if (product == null)
                    throw new ValidationException(
                        $"Product {requestItem.ProductId} was not found.");

                var lineTotal = product.Price * requestItem.Quantity;

                order.OrderItems.Add(new OrderItem
                {
                    ProductId = requestItem.ProductId,
                    Quantity = requestItem.Quantity,
                    UnitPrice = product.Price,
                    LineTotal = lineTotal
                });

                total += lineTotal;
            }

            order.TotalAmount = total;
        }
       
    }
}