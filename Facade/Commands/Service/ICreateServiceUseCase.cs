using Facade.DTO.Service;

namespace Facade.Commands.Service;

public interface ICreateServiceUseCase
{
    Task<Guid> ExecuteAsync(CreateServiceDto dto);
}
