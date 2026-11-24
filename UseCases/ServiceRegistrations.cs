using Facade.Commands.Employee;
using Facade.Queries.Employee;
using Microsoft.Extensions.DependencyInjection;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;
using Facade.Commands;
using Facade.Queries;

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
        // 4. Registrer useCases
        services.AddTransient<IAddServiceCommand, AddServiceUseCase>();
        services.AddTransient<IUpdateServiceCommand, UpdateServiceUseCase>();
        services.AddTransient<IGetServiceByIdQuery, GetServiceByIdUseCase>();
        services.AddTransient<IGetServiceByServiceNumberQuery, GetServiceByServiceNumberUseCase>();


        /* Produkter */

        return services;
    }
}
