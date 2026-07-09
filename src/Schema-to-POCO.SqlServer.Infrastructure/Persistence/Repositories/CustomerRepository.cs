using Microsoft.Extensions.Options;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Application.Common;
using Schema_to_POCO.SqlServer.Domain.Data;
using Schema_to_POCO.SqlServer.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Schema_to_POCO.SqlServer.Infrastructure.Persistence.Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private readonly dbContext _context;

        public CustomerRepository(IOptions<AppSettings> appsettings, dbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Customer>> GetAllAsync()
        {
            return await _context.Customers
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _context.Customers
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.CustomerId == id);
        }

        public async Task<Customer> AddAsync(Customer customer)
        {
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default)
        {
            _context.Customers.Update(customer);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);

            if (customer == null)
                return;

            _context.Customers.Remove(customer);

            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.Customers.AnyAsync(c => c.CustomerId == id);
        }

        public async Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default)
        {
            return await _context.Customers.AnyAsync(c => c.Email == email, cancellationToken);
        }

        public async Task<bool> HasOrdersAsync(int customerId, CancellationToken cancellationToken = default)
        {
            return await _context.Orders.AnyAsync(o => o.CustomerId == customerId, cancellationToken);
        }

    }

}
