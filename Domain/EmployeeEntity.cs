using Domain.Enums;
using Domain.ValueObjects.Employee;
using Domain.ValueObjects.Shared;

namespace Domain;

public class EmployeeEntity
{
    private const decimal FreelanceFactor = 1.25m;

    private readonly List<EmployeeCompetency> _competencies = new List<EmployeeCompetency>();

    public Guid EmployeeId { get; private set; }
    public int EmployeeNumber { get; private set; }
    public VOEmployeeName Name { get; private set; } = null!;
    public VOContactInfo ContactInfo { get; private set; } = null!;
    public bool IsFreelancer { get; private set; }
    public ExperienceLevel ExperienceLevel { get; private set; }

    /* Ydelser som medarbejder kan udføre. Kan kun ændres ud fra metoderne */
    public IReadOnlyCollection<EmployeeCompetency> Competencies => _competencies.AsReadOnly();

    /* Constructor til EF Core */
    private EmployeeEntity() { }

    public EmployeeEntity(
        VOEmployeeName name,
        VOContactInfo contactInfo,
        bool isFreelancer,
        ExperienceLevel experienceLevel,
        IEnumerable<Guid> serviceIds)
    {
        EmployeeId = Guid.NewGuid();
        ChangeName(name);
        ChangeContactInfo(contactInfo);
        ChangeFreelancerStatus(isFreelancer);
        ChangeExperienceLevel(experienceLevel);
        ChangeCompetencies(serviceIds);
    }

    public void ChangeName(VOEmployeeName name)
    {
        ArgumentNullException.ThrowIfNull(name);
        Name = name;
    }


    public void ChangeContactInfo(VOContactInfo contactInfo)
    {
        ArgumentNullException.ThrowIfNull(contactInfo);
        ContactInfo = contactInfo;
    }

    public void ChangeExperienceLevel(ExperienceLevel experienceLevel)
    {
        if (!Enum.IsDefined(experienceLevel))
        {
            throw new ArgumentOutOfRangeException(nameof(experienceLevel), "Ukendt erfaringsniveau.");
        }

        ExperienceLevel = experienceLevel;
    }

    public void ChangeFreelancerStatus(bool isFreelancer)
    {
        IsFreelancer = isFreelancer;
    }

    /* Tilføjer en kompetence. Gør intet hvis medarbejderen allerede har den */
    public void AddCompetency(Guid serviceId)
    {
        if (serviceId == Guid.Empty)
        {
            throw new ArgumentException("Ydelsen skal have et gyldigt id.", nameof(serviceId));
        }

        if (CanPerform(serviceId))
        {
            return;
        }

        _competencies.Add(new EmployeeCompetency(EmployeeId, serviceId));
    }

    /* Fjerner en kompetence. Medarbejder skal min. have én kompetence. */
    public void RemoveCompetency(Guid serviceId)
    {
        EmployeeCompetency? competency = _competencies.FirstOrDefault(c => c.ServiceId == serviceId);

        if (competency is null)
        {
            return;
        }

        if (_competencies.Count == 1)
        {
            throw new InvalidOperationException("En medarbejder skal have mindst én kompetence.");
        }

        _competencies.Remove(competency);
    }

    /* Oprettelse, redigering og erstatter listen. */
    public void ChangeCompetencies(IEnumerable<Guid> serviceIds)
    {
        ArgumentNullException.ThrowIfNull(serviceIds);

        List<Guid> newServiceIds = serviceIds.Distinct().ToList();

        if (newServiceIds.Count == 0)
        {
            throw new ArgumentException("En medarbejder skal have mindst én kompetence.", nameof(serviceIds));
        }

        // Tilføjer den nyeste først, så medarbejder aldrig har 0 kompetencer undervejs.
        foreach (Guid serviceId in newServiceIds)
        {
            AddCompetency(serviceId);
        }

        List<EmployeeCompetency> removed = _competencies
            .Where(c => !newServiceIds.Contains(c.ServiceId))
            .ToList();

        foreach (EmployeeCompetency competency in removed)
        {
            _competencies.Remove(competency);
        }
    }

    /* Anvendt af booking til at tjekke at en medarbejder er kvalificeret til ydelsen */
    public bool CanPerform(Guid serviceId)
    {
        return _competencies.Any(c => c.ServiceId == serviceId);
    }

    
    /* Freelancer har standard time pris * 1,25 (erfaringsniveau er ikke talt med) */
    // Afrundet til nærmeste krone (MidpointRounding.AwayFromZero).
    public decimal CalculateHourlyRate(decimal standardHourlyRate)
    {
        if (standardHourlyRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(standardHourlyRate), "Standardtimeprisen skal være større end 0.");
        }

        decimal factor = IsFreelancer ? FreelanceFactor : GetExperienceFactor(ExperienceLevel);

        return Math.Round(standardHourlyRate * factor, 0, MidpointRounding.AwayFromZero);
    }

    private static decimal GetExperienceFactor(ExperienceLevel experienceLevel)
    {
        return experienceLevel switch
        {
            ExperienceLevel.Junior => 0.85m,
            ExperienceLevel.Consultant => 1.00m,
            ExperienceLevel.Senior => 1.20m,
            ExperienceLevel.ChiefConsultant => 1.40m,
            _ => throw new ArgumentOutOfRangeException(nameof(experienceLevel))
        };
    }
}
