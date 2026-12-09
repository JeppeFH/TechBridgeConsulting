using Domain;
using Domain.ValueObjects.Customer;
using Domain.ValueObjects.Shared;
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

    public async Task<Guid> Execute(CreateCustomerDto dto)
    {
        //Sikrer at dto'en ikke er null
        ArgumentNullException.ThrowIfNull(dto);

        /* CVR skal være unikt tjekkes her så brugeren får en besked i stedet for databasefejl */
        List<CustomerEntity> customers = await _customerRepository.GetAll();

        if (customers.Any(c => c.CvrNumber == dto.CvrNumber.Trim()))
        {
            throw new InvalidOperationException("Der findes allerede en kunde med dette CVR-nummer.");
        }

        VOContactInfo contactInfo = new VOContactInfo(dto.Email, dto.PhoneNumber);
        VOCustomerAddress address = new VOCustomerAddress(
            dto.Street,
            dto.HouseNumber,
            dto.PostalCode,
            dto.City
            );

        CustomerEntity customer = new CustomerEntity(
            dto.CompanyName,
            dto.FoundingDate,
            dto.CvrNumber,
            dto.ContactPerson,
            contactInfo,
            dto.Notes,
            address
            );

        await _customerRepository.Add(customer);

        return customer.CustomerId;
    }
}

