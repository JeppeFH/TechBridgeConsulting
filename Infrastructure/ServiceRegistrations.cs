using Infrastructure.Interfaces;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ServiceRegistrations
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlServer(connectionString));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        /* services.AddScoped<ICustomerRepository, CustomerRepository>(); */
        services.AddScoped<IServiceRepository, ServiceRepository>();
        /* services.AddScoped<IProductRepository, ProductRepository>(); */

        // Tilføj registrering for CampaignRepository
        services.AddScoped<ICampaignRepository, CampaignRepository>();

        return services;
    }

    
}
