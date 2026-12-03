using Domain;
using Facade.DTO.Employee;
using Facade.Queries.Employee;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Employee;

/* Returnere alle medarbejder som DTO'er. Læser kun, ændrer ingenting. */
public class GetAllEmployeesQuery : IGetAllEmployeesQuery
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetAllEmployeesQuery(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<List<ReadEmployeeDto>> Execute()
    {
        List<EmployeeEntity> employees = await _employeeRepository.GetAll();

        return employees.Select(EmployeeMapper.ToDto).ToList();
    }
}
