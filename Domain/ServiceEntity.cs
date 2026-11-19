namespace Domain;

/* user story: Som administrativ bruger, vil jeg oprette og redigerer ydelser 
med timepris og standardvarighed, så de kan indgå i en booking og have korrekt prissætning. */
public class ServiceEntity
{
    public Guid ServiceId { get; private set; }
    public int ServiceNumber { get; private set; }
    public string ServiceName { get; private set; } = string.Empty;
    public decimal StandardHourlyRate { get; private set; }
    public decimal StandardDuration { get; private set; }

    private ServiceEntity() { }

    public ServiceEntity(int serviceNumber, string serviceName, decimal standardHourlyRate, decimal standardDuration)
    {
        if (serviceNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(serviceNumber), "Produktnummeret skal være større end 0.");
        }

        ServiceId = Guid.NewGuid();
        ServiceNumber = serviceNumber;
        EditService(serviceName, standardHourlyRate, standardDuration);
    }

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
