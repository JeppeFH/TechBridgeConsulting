using Facade.DTO.Employee;

namespace Facade.Commands.Employee;

public interface IUpdateEmployeeUseCase
{
    Task Execute(UpdateEmployeeDto dto);
}
