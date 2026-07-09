using Schema_to_POCO.Application.DTOs;
using Schema_to_POCO.SqlServer.Domain.Entities;

namespace Schema_to_POCO.Application.Mapper
{
    public static class CustomerMapper
    {
        public static IEnumerable<CustomerResponse> Map(IEnumerable<Customer> customer)
        {
            List<CustomerResponse> customers = new List<CustomerResponse>();

            foreach (var c in customer)
            {
                var customerResponse = new CustomerResponse
                {
                    Email = c.Email,
                    FirstName = c.FirstName,
                    Id = c.CustomerId,
                    LastName = c.LastName,
                    Country = c.Country,
                    City = c.City,
                    CreatedDate = c.CreatedDate,
                };
                customers.Add(customerResponse);
            }

            return customers;
        }

        public static CustomerResponse Map(Customer customer)
        {
            var customerResponse = new CustomerResponse
            {
                Email = customer.Email,
                FirstName = customer.FirstName,
                City = customer.City,
                Country = customer.Country,
                Id = customer.CustomerId,
                LastName = customer.LastName,
                CreatedDate = customer.CreatedDate,
            };

            return customerResponse;
        }

        public static Customer Map(CustomerRequest customerRequest)
        {
            var customer = new Customer
            {
                Email = customerRequest.Email,
                FirstName = customerRequest.FirstName,
                CustomerId = customerRequest.Id,
                LastName = customerRequest.LastName,
                City = customerRequest.City,
                Country = customerRequest.Country
            };

            return customer;
        }
    }
}
