using Facade.DTO.Service;

namespace Facade.Commands.Service;

public interface IUpdateServiceUseCase
{
    Task ExecuteAsync(UpdateServiceDto dto);
}
