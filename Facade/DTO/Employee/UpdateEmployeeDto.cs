using Domain.Enums;

namespace Facade.DTO.Employee;
public class UpdateEmployeeDto
{
    public Guid EmployeeId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
    public bool IsFreelancer { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public List<Guid> ServiceIds { get; set; } = new List<Guid>();
}
