using Domain;
using Facade.DTO.Customer;

namespace UseCases.Mapping;

internal static class CustomerMapper
{
    internal static ReadCustomerDto ToDto(CustomerEntity customer)
    {
        return new ReadCustomerDto
        {
            CustomerId = customer.CustomerId,
            CustomerNumber = customer.CustomerNumber,
            CompanyName = customer.CompanyName,
            FoundingDate = customer.FoundingDate,
            CvrNumber = customer.CvrNumber,
            ContactPerson = customer.ContactPerson,
            PhoneNumber = customer.ContactInfo.PhoneNumber,
            Email = customer.ContactInfo.Email,
            Street = customer.Address.Street,
            HouseNumber = customer.Address.HouseNumber,
            PostalCode = customer.Address.PostalCode,
            City = customer.Address.City,
            Notes = customer.Notes
        };
    }
}
