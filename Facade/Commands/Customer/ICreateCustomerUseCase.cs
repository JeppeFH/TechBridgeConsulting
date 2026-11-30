using Facade.DTO.Customer;

namespace Facade.Commands.Customer;

public interface ICreateCustomerUseCase
{
    Task<Guid> ExecuteAsync(CreateCustomerDto dto);
}
