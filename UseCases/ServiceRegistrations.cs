using Microsoft.Extensions.DependencyInjection;

using Facade.Commands.Employee;
using Facade.Queries.Employee;
using Facade.Commands.Booking;
using Facade.Queries.Booking;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;
using UseCases.Commands.Booking;
using UseCases.Queries.Booking;

using UseCases.Commands.Service;
using UseCases.Queries.Service;
using Facade.Commands.Service;
using Facade.Queries.Service;

using Facade.Commands.Product;
using Facade.Queries.Product;
using UseCases.Commands.Product;
using UseCases.Queries.Product;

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
        services.AddScoped<ICreateProductUseCase, CreateProductUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
        services.AddScoped<IGetAllProductsQuery, GetAllProductsQuery>();
        services.AddScoped<IGetProductByIdQuery, GetProductByIdQuery>();


        /* Booking */
        services.AddScoped<ICreateBookingUseCase, CreateBookingUseCase>();
        services.AddScoped<IUpdateBookingUseCase, UpdateBookingUseCase>();
        services.AddScoped<IGetAllBookingsQuery, GetAllBookingsQuery>();
        services.AddScoped<IGetBookingByIdQuery, GetBookingByIdQuery>();

        return services;
    }
}
