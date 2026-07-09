using Schema_to_POCO.Application.DTOs;
using Schema_to_POCO.Application.Exceptions;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Application.Mapper;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repository;

        public CustomerService(ICustomerRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<CustomerResponse>> GetCustomersAsync()
        {
            var customers = await _repository.GetAllAsync();
            return CustomerMapper.Map(customers);
        }

        public async Task<CustomerResponse?> GetCustomerAsync(int id)
        {
            var customer = await _repository.GetByIdAsync(id);

            if (customer == null)
            {
                throw new NotFoundException(nameof(Customer), id);
            }

            return CustomerMapper.Map(customer);

        }

        public async Task<CustomerResponse> CreateCustomerAsync(CustomerRequest customerRequest)
        {
            if (await _repository.EmailExistsAsync(customerRequest.Email))
            {
                throw new ConflictException(
                    $"Customer with email '{customerRequest.Email}' already exists.");
            }

            var customerEntity = CustomerMapper.Map(customerRequest);

            var customerEntityResult = await _repository.AddAsync(customerEntity);

            return CustomerMapper.Map(customerEntityResult);
        }

        public async Task UpdateCustomerAsync(CustomerRequest customerRequest, CancellationToken cancellationToken = default)
        {
            var existing = await _repository.GetByIdAsync(customerRequest.Id, cancellationToken);

            if (existing == null)
                throw new NotFoundException(nameof(Customer), customerRequest.Id);

            if (existing.Email != customerRequest.Email &&
                await _repository.EmailExistsAsync(customerRequest.Email, cancellationToken))
            {
                throw new ConflictException(
                    $"Email '{customerRequest.Email}' is already in use.");
            }

            var customerEntity = CustomerMapper.Map(customerRequest);
            await _repository.UpdateAsync(customerEntity, cancellationToken);
        }

        public async Task DeleteCustomerAsync(int id, CancellationToken cancellationToken = default)
        {
            if (await _repository.HasOrdersAsync(id, cancellationToken))
            {
                throw new ConflictException(
                    "Customer cannot be deleted because they have existing orders.");
            }
            await _repository.DeleteAsync(id);
        }
            
    }
}
