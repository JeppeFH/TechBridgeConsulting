using Domain;
using Facade.DTO.Employee;
using Facade.Queries.Employee;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Employee;
public class GetEmployeeByIdQuery : IGetEmployeeByIdQuery
{
    private readonly IEmployeeRepository _employeeRepository;

    public GetEmployeeByIdQuery(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<ReadEmployeeDto?> Execute(Guid employeeId)
    {
        EmployeeEntity? employee = await _employeeRepository.GetById(employeeId);

        if (employee is null)
        {
            return null;
        }

        return EmployeeMapper.ToDto(employee);
    }
}
