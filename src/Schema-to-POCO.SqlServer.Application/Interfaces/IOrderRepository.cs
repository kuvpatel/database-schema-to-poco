using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface IOrderRepository
    {
        Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default);

        Task<IReadOnlyList<Order>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken = default);

        Task<Order> CreateAsync(Order order, CancellationToken cancellationToken = default);

        Task UpdateAsync(Order order, CancellationToken cancellationToken = default);

        Task DeleteAsync(int orderId, CancellationToken cancellationToken = default);

        Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken = default);

    }
}
