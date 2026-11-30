namespace Domain;

/* user story: Som administrativ bruger, vil jeg oprette og redigere ydelser 
med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */
public class ServiceEntity
{
    public Guid ServiceId { get; private set; }
    public int ServiceNumber { get; private set; } 
    public string ServiceName { get; private set; } = string.Empty;
    public decimal StandardHourlyRate { get; private set; }
    public decimal StandardDuration { get; private set; }

    // Constructor til EF Core
    private ServiceEntity() { }

     
    public ServiceEntity(string serviceName, decimal standardHourlyRate, decimal standardDuration)
    {
        ServiceId = Guid.NewGuid();
        EditService(serviceName, standardHourlyRate, standardDuration);
    }

    /* Bruges både ved oprettelse og redigering så valideringen kun står ét sted */
    public void EditService(string serviceName, decimal standardHourlyRate, decimal standardDuration)
    {
        if (string.IsNullOrWhiteSpace(serviceName))
        {
            throw new ArgumentException("Ydelsens navn må ikke være tomt.", nameof(serviceName));
        }

        if (standardHourlyRate <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(standardHourlyRate), "Standardtimeprisen skal være større end 0.");
        }

        if (standardDuration <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(standardDuration), "Standardvarigheden skal være større end 0.");
        }

        ServiceName = serviceName.Trim();
        StandardHourlyRate = standardHourlyRate;
        StandardDuration = standardDuration;
    }
}
