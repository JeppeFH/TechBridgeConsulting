using Domain;
using Domain.ValueObjects.Customer;
using Facade.Commands.Customer;
using Facade.DTO.Customer;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Customer;

/* US01.1: Opret kunde */
public class CreateCustomerUseCase : ICreateCustomerUseCase
{
    private readonly ICustomerRepository _customerRepository;

    public CreateCustomerUseCase(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateCustomerDto dto)
    {
        //Sikrer at dto'en ikke er null
        ArgumentNullException.ThrowIfNull(dto);

        CustomerAddressValueObject address = new CustomerAddressValueObject(
            dto.Street,
            dto.HouseNumber,
            dto.PostalCode,
            dto.City
            );

        var customer = new CustomerEntity(
        dto.CompanyName,
        dto.FoundingDate,
        dto.CvrNumber,
        dto.ContactPerson,
        dto.Email,
        dto.TelephoneNumber,
        dto.Notes,
        address
        );

        await _customerRepository.Add(customer);

        return customer.CustomerId;
    }
}

