using Facade.DTO.Employee;

namespace Facade.Queries.Employee;

public interface IGetAllEmployeesQuery
{
    Task<List<ReadEmployeeDto>> Execute();
}
