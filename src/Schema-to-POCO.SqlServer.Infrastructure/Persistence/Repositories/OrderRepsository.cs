using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Schema_to_POCO.Application.Common;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.SqlServer.Domain.Data;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Infrastructure.Persistence.Repositories
{
    public class OrderRepository : IOrderRepository
    {
        private readonly dbContext _context;

        public OrderRepository(IOptions<AppSettings> appsettings, dbContext context)
        {
            _context = context;
        }

        public async Task<Order?> GetByIdAsync(int orderId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .Include(o => o.Customer)
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    o => o.OrderId == orderId,
                    cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetByCustomerAsync(int customerId, CancellationToken cancellationToken)
        {
            return await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(i => i.Product)
                .Where(o => o.CustomerId == customerId)
                .OrderByDescending(o => o.OrderDate)
                .AsNoTracking()
                .ToListAsync(cancellationToken);
        }

        public async Task<Order> CreateAsync(Order order, CancellationToken cancellationToken)
        {
            _context.Orders.Add(order);
            await _context.SaveChangesAsync(cancellationToken);
            return order;
        }

        public async Task UpdateAsync(Order order, CancellationToken cancellationToken)
        {
            var existing = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(
                    o => o.OrderId == order.OrderId,
                    cancellationToken);

            if (existing == null)
                throw null;

            existing.OrderDate = order.OrderDate;
            existing.CustomerId = order.CustomerId;
            existing.TotalAmount = order.TotalAmount;

            _context.OrderItems.RemoveRange(existing.OrderItems);

            existing.OrderItems.Clear();

            foreach (var item in order.OrderItems)
            {
                existing.OrderItems.Add(item);
            }

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task DeleteAsync(int orderId, CancellationToken cancellationToken)
        {
            var order = await _context.Orders
                .FirstOrDefaultAsync(
                    x => x.OrderId == orderId,
                    cancellationToken);

            if (order == null)
                return;

            _context.Orders.Remove(order);

            await _context.SaveChangesAsync(cancellationToken);
        }

        public async Task<IReadOnlyList<Order>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .Include(o => o.Customer)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .AsNoTracking()
                .OrderByDescending(o => o.OrderDate)
                .ToListAsync(cancellationToken);
                }

        public async Task<bool> ExistsAsync(int orderId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders
                .AnyAsync(
                    o => o.OrderId == orderId,
                    cancellationToken);
        }

    }
}