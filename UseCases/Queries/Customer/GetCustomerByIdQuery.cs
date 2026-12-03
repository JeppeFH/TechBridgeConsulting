using Domain;
using Facade.DTO.Customer;
using Facade.Queries.Customer;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Customer;

public class GetCustomerByIdQuery : IGetCustomerByIdQuery
{
    private readonly ICustomerRepository _customerRepository;

    public GetCustomerByIdQuery(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<ReadCustomerDto?> Execute(Guid customerId)
    {
        CustomerEntity? customer = await _customerRepository.GetById(customerId);

        if (customer is null)
        {
            return null;
        }

        return CustomerMapper.ToDto(customer);
    }
}

