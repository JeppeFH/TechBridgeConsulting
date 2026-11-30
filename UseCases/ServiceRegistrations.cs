using Microsoft.Extensions.DependencyInjection;

using Facade.Commands.Employee;
using Facade.Queries.Employee;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;

using UseCases.Commands.Service;
using UseCases.Queries.Service;
using Facade.Commands.Service;
using Facade.Queries.Service;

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
        services.AddScoped<ICreateServiceUseCase, CreateServiceUseCase>();
        services.AddScoped<IUpdateServiceUseCase, UpdateServiceUseCase>();
        services.AddScoped<IGetServiceByIdQuery, GetServiceByIdQuery>();
        services.AddScoped<IGetAllServicesQuery, GetAllServicesQuery>(); 

        /* Produkter */


        return services;
    }
}
