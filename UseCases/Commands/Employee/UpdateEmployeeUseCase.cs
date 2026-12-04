using Domain;
using Domain.ValueObjects.Employee;
using Domain.ValueObjects.Shared;
using Facade.Commands.Employee;
using Facade.DTO.Employee;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Employee;

/* US02.1: Rediger medarbejder */
// Procesflow: Load medarbejdere, rediger gennem domæne-metoder, og gem det.

public class UpdateEmployeeUseCase : IUpdateEmployeeUseCase
{
    private readonly IEmployeeRepository _employeeRepository;

    public UpdateEmployeeUseCase(IEmployeeRepository employeeRepository)
    {
        _employeeRepository = employeeRepository;
    }

    public async Task Execute(UpdateEmployeeDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        /* Loader medarbejdere. */
        EmployeeEntity? employee = await _employeeRepository.GetById(dto.EmployeeId);

        if (employee is null)
        {
            throw new InvalidOperationException("Medarbejderen findes ikke.");
        }

        /* Rediger igennem domænet. */ 
        employee.ChangeName(new VOEmployeeName(dto.FirstName, dto.LastName));
        employee.ChangeContactInfo(new VOContactInfo(dto.Email, dto.PhoneNumber));
        employee.ChangeExperienceLevel(dto.ExperienceLevel);
        employee.ChangeFreelancerStatus(dto.IsFreelancer);
        employee.ChangeCompetencies(dto.ServiceIds);

        /* Gem ændringer. */
        await _employeeRepository.Update(employee);
    }
}
