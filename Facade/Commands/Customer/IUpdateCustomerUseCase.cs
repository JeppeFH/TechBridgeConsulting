using Facade.DTO.Customer;

namespace Facade.Commands.Customer;

public interface IUpdateCustomerUseCase
{
    Task Execute(UpdateCustomerDto dto);
}
