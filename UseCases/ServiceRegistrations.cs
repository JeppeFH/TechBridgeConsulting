using Facade.Commands.Employee;
using Facade.Queries.Employee;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;

using Facade.Commands.Product;
using Facade.Queries.Product;
using UseCases.Commands.Product;
using UseCases.Queries.Product;

using Microsoft.Extensions.DependencyInjection;

namespace UseCases;

public static class ServiceRegistrations
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        /* Medarbejdere */
        services.AddScoped<ICreateEmployeeUseCase, CreateEmployeeUseCase>();
        services.AddScoped<IUpdateEmployeeUseCase, UpdateEmployeeUseCase>();
        services.AddScoped<IGetAllEmployeesQuery, GetAllEmployeesQuery>();
        services.AddScoped<IGetEmployeeByIdQuery, GetEmployeeByIdQuery>();

        /* Kunder */

        /* Ydelser */

        /* Produkter */
        services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
        services.AddScoped<IGetAllProductsQuery, GetAllProductsQuery>();
        services.AddScoped<IGetProductByIdQuery, GetProductByIdQuery>();

        return services;
    }
}
