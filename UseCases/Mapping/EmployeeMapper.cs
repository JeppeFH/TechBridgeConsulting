using Domain;
using Facade.DTO.Employee;

namespace UseCases.Mapping;

/* Konvertere domæne-entiteten til DTO'en i Facade som UI modtager */
// Holder det et sted, så alle queries returneres i samme format.
internal static class EmployeeMapper
{
    public static ReadEmployeeDto ToDto(EmployeeEntity employee)
    {
        return new ReadEmployeeDto
        {
            EmployeeId = employee.EmployeeId,
            EmployeeNumber = employee.EmployeeNumber,
            FirstName = employee.Name.FirstName,
            LastName = employee.Name.LastName,
            FullName = employee.Name.FullName,
            Email = employee.ContactInfo.Email,
            PhoneNumber = employee.ContactInfo.PhoneNumber,
            IsFreelancer = employee.IsFreelancer,
            ExperienceLevel = employee.ExperienceLevel,
            ServiceIds = employee.Competencies.Select(c => c.ServiceId).ToList()
        };
    }
}
