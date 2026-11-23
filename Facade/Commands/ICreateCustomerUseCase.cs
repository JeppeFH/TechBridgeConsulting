using Facade.DTO;

namespace Facade.Commands;

public interface ICreateCustomerUseCase
{
    Task<Guid> ExecuteAsync(CreateCustomerDto dto);
}
