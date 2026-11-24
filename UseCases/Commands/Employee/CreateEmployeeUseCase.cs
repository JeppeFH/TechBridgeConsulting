using Domain;
using Domain.ValueObjects.Employee;
using Facade.Commands.Employee;
using Facade.DTO.Employee;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Employee;

/* US02.1: Opret medarbejder */
public class CreateEmployeeUseCase : ICreateEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public CreateEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task<Guid> Execute(CreateEmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        /* Bygger value objects (kaster fejl hvis de er forkerte) */
        EmployeeName name = new EmployeeName(dto.FirstName, dto.LastName);
        ContactInfo contactInfo = new ContactInfo(dto.Email, dto.PhoneNumber);

        EmployeeEntity employee = new EmployeeEntity(
            name,
            contactInfo,
            dto.IsFreelancer,
            dto.ExperienceLevel,
            dto.ServiceIds);

        await _employeeRepository.Add(employee);

        return employee.EmployeeId;
    }
}
