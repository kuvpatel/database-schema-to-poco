using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface ICustomerRepository
    {
        Task<IEnumerable<Customer>> GetAllAsync();

        Task<Customer?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        Task<Customer> AddAsync(Customer customer);

        Task UpdateAsync(Customer customer, CancellationToken cancellationToken = default);

        Task DeleteAsync(int id);

        Task<bool> ExistsAsync(int id);

        Task<bool> EmailExistsAsync(string email, CancellationToken cancellationToken = default);

        Task<bool> HasOrdersAsync(int customerId, CancellationToken cancellationToken = default);
    }

}