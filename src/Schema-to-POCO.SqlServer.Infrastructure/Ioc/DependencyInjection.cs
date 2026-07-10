using Microsoft.Extensions.DependencyInjection;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Infrastructure.Persistence.Repositories;
using Schema_to_POCO.SqlServer.Infrastructure.Persistence.Repositories;

namespace Schema_to_POCO.Infrastructure.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            services.AddScoped<ICustomerRepository, CustomerRepository>();
            services.AddScoped<IOrderRepository, OrderRepository>();
            services.AddScoped<IProductRepository, ProductRepository>();
            services.AddScoped<ICategoryRepository, CategoryRepository>();
            return services;
        }
    }
}
