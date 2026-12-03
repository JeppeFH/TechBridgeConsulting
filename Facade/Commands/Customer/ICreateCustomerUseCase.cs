using Facade.DTO.Customer;

namespace Facade.Commands.Customer;

public interface ICreateCustomerUseCase
{
    Task<Guid> Execute(CreateCustomerDto dto);
}
