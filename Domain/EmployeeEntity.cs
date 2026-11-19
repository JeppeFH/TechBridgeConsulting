using Domain.Enums;
using Domain.ValueObjects.Employee;

namespace Domain;

public class EmployeeEntity
{

    private const decimal FreelanceFactor = 1.25m;

    public Guid EmployeeId { get; private set; }
    // private readonly List<ServiceEntity> _competencies = new List<ServiceEntity>(); 
    public EmployeeName Name { get; private set; } = null!;
    public ContactInfo ContactInfo { get; private set; } = null!;
    public bool IsFreelancer { get; private set; }
    public ExperienceLevel ExperienceLevel { get; private set; }

    /* public IReadOnlyCollection<ServiceEntity> Competencies =>
        _competencies.AsReadOnly();>
    */

    // For EF Core
    private EmployeeEntity() { }

    public EmployeeEntity(
        EmployeeName name,
        ContactInfo contactInfo,
        bool isFreelancer,
        ExperienceLevel experienceLevel
        // IEnumerable<ServiceEntity> competencies)
        )
    {
        EmployeeId = Guid.NewGuid();
        Name = name;
        ContactInfo = contactInfo;
        IsFreelancer = isFreelancer;
        ExperienceLevel = experienceLevel;


        /* foreach (ServiceEntity service in competencies)
        {
            AddCompetency(service);
        }

        if (_compentencies.Count == 0)
        {
            throw new ArgumentException("Medarbejder skal have mindst én kompetence.", nameof(competencies));
        }
        */
    }

    /* METODER */
    public void ChangeName(EmployeeName name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }

    public void ChangeContactInfo(ContactInfo contactInfo)
    {
        ArgumentNullException.ThrowIfNull(contactInfo);
        ContactInfo = contactInfo;
    }

    public void ChangeExperienceLevel(ExperienceLevel experienceLevel)
    {
        ExperienceLevel = experienceLevel;
    }

    public void ChangeFreeLancerStatus(bool isFreelancer)
    {
        IsFreelancer = isFreelancer;
    }

    /*
    public void AddCompetency(ServiceEntity service)
    {
        ArgumentNullException.ThrowIfNull(service);

        if (CanPerform(service.serviceId))
        {
            return;
        }

        _competencies.Add(service);
    }
    */

    /*
    public void RemoveCompetency(Guid serviceId)
    {
        ArgumentNullException.ThrowIfNull(serviceId);
        if (!CanPerform(serviceId))
        {
            return;
        }
        // _competencies.Remove(service);
    }
    */



}
