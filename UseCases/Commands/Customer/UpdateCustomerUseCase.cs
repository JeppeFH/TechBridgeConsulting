using Domain;
using Domain.ValueObjects.Shared;
using Domain.ValueObjects.Customer;
using Facade.Commands.Customer;
using Facade.DTO.Customer;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Customer;

public class UpdateCustomerUseCase : IUpdateCustomerUseCase
{
    private readonly ICustomerRepository _customerRepository;

    public UpdateCustomerUseCase(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task Execute(UpdateCustomerDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto); 

        /* Henter kunden */
        CustomerEntity? customer = await _customerRepository.GetById(dto.CustomerId);

        if (customer is null)
        {
            throw new InvalidOperationException("Kunden findes ikke.");
        }

        /* Rediger igennem domænet */
        customer.ChangeCompanyName(dto.CompanyName);
        customer.ChangeFoundingDate(dto.FoundingDate);
        customer.ChangeCvrNumber(dto.CvrNumber);
        customer.ChangeContactPerson(dto.ContactPerson);
        customer.ChangeAddress(new VOCustomerAddress(dto.Street, dto.HouseNumber, dto.PostalCode, dto.City));
        customer.ChangeContactInfo(new VOContactInfo(dto.Email, dto.PhoneNumber));
        customer.ChangeNotes(dto.Notes);

        /* Gem ændringer */
        await _customerRepository.Update(customer);
    }
}
