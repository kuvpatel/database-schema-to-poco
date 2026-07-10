using Microsoft.Extensions.DependencyInjection;
using Schema_to_POCO.Application.Interfaces;
using Schema_to_POCO.Application.Services;
using Schema_to_POCO.SqlServer.Application.Services;

namespace Schema_to_POCO.Application.Ioc
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddScoped<ICustomerService, CustomerService>();
            services.AddScoped<IOrderService, OrderService>();
            services.AddScoped<ICategoryService, CategoryService>();
            services.AddScoped<IProductService, ProductService>();

            return services;
        }
    }
}
