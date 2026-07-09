using Schema_to_POCO.Application.DTOs;

namespace Schema_to_POCO.Application.Interfaces
{
    public interface ICustomerService
    {
        Task<IEnumerable<CustomerResponse>> GetCustomersAsync();

        Task<CustomerResponse?> GetCustomerAsync(int id);

        Task<CustomerResponse> CreateCustomerAsync(CustomerRequest customer);

        Task UpdateCustomerAsync(CustomerRequest customer, CancellationToken cancellationToken = default);

        Task DeleteCustomerAsync(int id, CancellationToken cancellationToken = default);

    }
}