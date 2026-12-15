using Microsoft.Extensions.DependencyInjection;

using Facade.Commands.Employee;
using Facade.Queries.Employee;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;

using Facade.Commands.Customer;
using UseCases.Commands.Customer;
using Facade.Queries.Customer;
using UseCases.Queries.Customer;

using UseCases.Commands.Service;
using UseCases.Queries.Service;
using Facade.Commands.Service;
using Facade.Queries.Service;

using Facade.Commands.Product;
using Facade.Queries.Product;
using UseCases.Commands.Product;
using UseCases.Queries.Product;

using Facade.Commands.Campaign;
using Facade.Queries.Campaign;
using UseCases.Commands.Campaign;
using UseCases.Queries.Campaign;

using Facade.Commands.Booking;
using Facade.Queries.Booking;
using UseCases.Commands.Booking;
using UseCases.Queries.Booking;

using Facade.Queries.Discount;
using UseCases.Queries.Discount;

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
        services.AddScoped<ICreateCustomerUseCase, CreateCustomerUseCase>();
        services.AddScoped<IUpdateCustomerUseCase, UpdateCustomerUseCase>();
        services.AddScoped<IGetAllCustomersQuery, GetAllCustomersQuery>();
        services.AddScoped<IGetCustomerByIdQuery, GetCustomerByIdQuery>();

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

        /* Kampagner */
        services.AddScoped<ICreateCampaignUseCase, CreateCampaignUseCase>();
        services.AddScoped<IUpdateCampaignUseCase, UpdateCampaignUseCase>();
        services.AddScoped<IGetAllCampaignsQuery, GetAllCampaignsQuery>();
        services.AddScoped<IGetCampaignByIdQuery, GetCampaignById>();
        
        /* Booking */
        services.AddScoped<ICreateBookingUseCase, CreateBookingUseCase>();
        services.AddScoped<IUpdateBookingUseCase, UpdateBookingUseCase>();
        services.AddScoped<IGetAllBookingsQuery, GetAllBookingsQuery>();
        services.AddScoped<IGetBookingByIdQuery, GetBookingByIdQuery>();
        services.AddScoped<IGetBookingPricePreviewQuery, GetBookingByPricePreviewQuery>();

        /* Rabat */
        services.AddScoped<IGetBestDiscountQuery, GetBestDiscountQuery>();

        return services;
    }
}
