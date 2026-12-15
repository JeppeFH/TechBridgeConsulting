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
    private readonly IBookingRepository _bookingRepository;

    public GetAllCustomersQuery(
        ICustomerRepository customerRepository,
        IBookingRepository bookingRepository
        )
    {
        _customerRepository = customerRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<List<ReadCustomerDto>> Execute()
    {
        List<CustomerEntity> customers = await _customerRepository.GetAll();
        Dictionary<Guid, int> completed = await _bookingRepository.CountCompletedBookingsPerCustomer();

        /* Kunder uden gennemførte bookinger findes ikke i opslaget og får 0 */
        return customers
            .Select(c => CustomerMapper.ToDto(c, completed.GetValueOrDefault(c.CustomerId)))
            .ToList();
    }
}
