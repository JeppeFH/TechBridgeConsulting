using Facade.DTO.Employee;

namespace Facade.Commands.Employee;

public interface ICreateEmployeeUseCase
{
    Task<Guid> Execute(CreateEmployeeDto dto);
}
