using Domain;
using Facade.DTO.Customer;
using Facade.Queries.Customer;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Customer;

public class GetCustomerByIdQuery : IGetCustomerByIdQuery
{
    private readonly ICustomerRepository _customerRepository;
    private readonly IBookingRepository _bookingRepository;

    public GetCustomerByIdQuery(
        ICustomerRepository customerRepository,
        IBookingRepository bookingRepository
        )
    {
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<ReadCustomerDto?> Execute(Guid customerId)
    {
        CustomerEntity? customer = await _customerRepository.GetById(customerId);

        if (customer is null)
        {
            return null;
        }

        int completed = await _bookingRepository.CountCompletedBookings(customerId);
        return CustomerMapper.ToDto(customer, completed);
    }
}

