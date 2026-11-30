using Facade.DTO.Employee;

namespace Facade.Queries.Employee;

public interface IGetEmployeeByIdQuery
{
    /* ! (Returnerer intet hvis medarbejder ikke findes.) */
    Task<EmployeeDto?> Execute(Guid employeeId);
}
