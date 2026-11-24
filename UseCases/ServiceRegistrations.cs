using Facade.Commands.Employee;
using Facade.Queries.Employee;
using Microsoft.Extensions.DependencyInjection;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;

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

        return services;
    }
}
