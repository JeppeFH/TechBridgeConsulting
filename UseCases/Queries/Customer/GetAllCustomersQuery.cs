using Domain;
using Facade.DTO.Customer;
using Facade.Queries.Customer;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Customer;

/* Returnerer alle kunder som DTO'er. Læser kun, ændrer ingenting. */
public class GetAllCustomersQuery : IGetAllCustomersQuery
{
    private readonly ICustomerRepository _customerRepository;

    public GetAllCustomersQuery(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<List<ReadCustomerDto>> Execute()
    {
        List<CustomerEntity> customers = await _customerRepository.GetAll();

        return customers.Select(CustomerMapper.ToDto).ToList();
    }

}
