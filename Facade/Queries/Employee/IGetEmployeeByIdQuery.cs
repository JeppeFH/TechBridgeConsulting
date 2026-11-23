using Facade.DTO.Employee;

namespace Facade.Queries.Employee;

public interface IGetEmployeeByIdQuery
{
    /* ! (returnere intet hvis medarbejder ikke findes.) */
    Task<EmployeeDto?> Execute(Guid employeeId);
}
