using Domain.Enums;

namespace Domain;

public class CampaignEntity
{
    private readonly List<CampaignService> _services = new List<CampaignService>();

    public Guid CampaignId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public CampaignType Type { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal DiscountPercentage { get; private set; }

    public IReadOnlyCollection<CampaignService> Services => _services.AsReadOnly();

    private CampaignEntity()
    {
    }

    public CampaignEntity(string name, CampaignType type, DateOnly startDate, DateOnly endDate,
        decimal discountPercentage, IEnumerable<Guid> serviceIds)
    {
        CampaignId = Guid.NewGuid();
        EditCampaign(name, type, startDate, endDate, discountPercentage, serviceIds);
    }


    public void EditCampaign(string name, CampaignType type, DateOnly startDate, DateOnly endDate,
        decimal discountPercentage, IEnumerable<Guid> serviceIds)
    {

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Kampagnens navn må ikke være tomt.", nameof(name));
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentOutOfRangeException(nameof(type), "Ukendt kampagnetype.");
        }

        if (startDate == default || endDate == default)
        {
            throw new ArgumentException("Startdato og slutdato skal angives.", nameof(startDate));
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("Slutdatoen kan ikke ligge før startdatoen", nameof(endDate));
        }

        if (discountPercentage <= 0 || discountPercentage > 100)
        {
            throw new ArgumentOutOfRangeException(nameof(discountPercentage), "Kampagnerabatten skal være over 0 og højst 100%");
        }


        ArgumentNullException.ThrowIfNull(serviceIds);


        List<Guid> newServiceIds = serviceIds.Distinct().ToList();

        if (newServiceIds.Count == 0 || newServiceIds.Contains(Guid.Empty))
        {
            throw new ArgumentException("Kampagnen skal gælde for mindst én gyldig ydelse", nameof(serviceIds));
        }

        Name = name.Trim();
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;

        /* Løkken går igennem hver ydelse i den nye liste og tilføjer den kun hvis kampagnen ikke gælder
           for den i forvejen. Det sikrer at samme ydelse ikke kommer med flere gange. */
        foreach (Guid serviceId in newServiceIds)
        {
            if (!AppliesToService(serviceId))
            {
                _services.Add(new CampaignService(CampaignId, serviceId));
            }
        }

        _services.RemoveAll(s => !newServiceIds.Contains(s.ServiceId));
    }

    /* Bruges af kampagneberegneren, tjekker om kampagnen er aktiv på bookingens dato */
    public bool IsCampaignActive(DateOnly date)
    {
        return date >= StartDate && date <= EndDate;
    }

    /* Bruges også af kampagneberegneren. Tjekker om kampagnen gælder for den ydelse */
    public bool AppliesToService(Guid serviceId)
    {
        return _services.Any(s => s.ServiceId == serviceId);
    }

}
