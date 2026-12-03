using Facade.DTO.Customer;

namespace Facade.Queries.Customer;

public interface IGetCustomerByIdQuery
{
    Task<ReadCustomerDto?> Execute(Guid customerId);
}
