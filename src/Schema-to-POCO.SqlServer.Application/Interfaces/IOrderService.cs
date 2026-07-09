using Schema_to_POCO.Application.DTOs.Orders;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface IOrderService
    {
        Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<OrderResponse>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default);

        Task<OrderResponse> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);

        Task<OrderResponse> CreateAsync(OrderRequest request, CancellationToken cancellationToken = default);

        Task UpdateAsync(int id, OrderRequest request, CancellationToken cancellationToken = default);

        Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);

    }
}