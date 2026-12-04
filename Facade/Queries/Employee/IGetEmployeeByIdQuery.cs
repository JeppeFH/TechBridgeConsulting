using Facade.DTO.Employee;

namespace Facade.Queries.Employee;

public interface IGetEmployeeByIdQuery
{
    Task<ReadEmployeeDto?> Execute(Guid employeeId);
}
