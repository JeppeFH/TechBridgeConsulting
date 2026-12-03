using Domain.Enums;

namespace Facade.DTO.Employee;
public class ReadEmployeeDto
{
    public Guid EmployeeId { get; set; }
    public int EmployeeNumber { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public bool IsFreelancer { get; set; }
    public ExperienceLevel ExperienceLevel { get; set; }
    public List<Guid> ServiceIds { get; set; } = new List<Guid>();
}
