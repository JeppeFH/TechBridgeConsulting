using Facade.DTO.Customer;

namespace Facade.Queries.Customer;

public interface IGetAllCustomersQuery
{
    Task<List<ReadCustomerDto>> Execute();
}
