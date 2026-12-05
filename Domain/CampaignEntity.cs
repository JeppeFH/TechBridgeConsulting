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

    public CampaignEntity(string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, IEnumerable<Guid> serviceIds)
    {
        CampaignId = Guid.NewGuid();
        EditCampaign(name, type, startDate, endDate, discountPercentage, serviceIds);
    }


    public void EditCampaign(string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, IEnumerable<Guid> serviceIds)
    {
        ArgumentExceptions(name, type, startDate, endDate, discountPercentage, serviceIds);

        Name = name.Trim();
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;


        List<Guid> newServiceIds = serviceIds.Distinct().ToList();

        foreach (Guid id in newServiceIds)
        {
            if (!_services.Any(s => s.ServiceId == id))
            {
                _services.Add(new CampaignService(CampaignId, id));
            }
        }

        _services.RemoveAll(s => !newServiceIds.Contains(s.ServiceId));
    }

    public void ArgumentExceptions(string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, IEnumerable<Guid> serviceIds)
    {

        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("kampagnen skal have et navn", nameof(name));
        }

        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException("Ukendt kampagnetype", nameof(type));
        }

        if (startDate == default)
        {
            throw new ArgumentException("Startdato skal angives", nameof(startDate));
        }

        if (endDate == default)
        {
            throw new ArgumentException("slutdato skal angives", nameof(endDate));
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("slutdato skal ligge efter startdatoen", nameof(endDate));
        }

        if (discountPercentage <= 0 || discountPercentage > 100)
        {
            throw new ArgumentException("kampagne rabatten må ikke være 0 eller over 100% ", nameof(discountPercentage));
        }

        if (serviceIds is null || !serviceIds.Any())
        {
            throw new ArgumentException("Kampagnen skal gælde for mindst én ydelse.", nameof(serviceIds));
        }

        if (serviceIds.Contains(Guid.Empty))
        {
            throw new ArgumentException("Ydelserne skal have et gyldigt id.", nameof(serviceIds));
        }
    }

    public  bool IsCampaignActive(DateOnly bookingDate)
    {
        if (bookingDate >= StartDate && bookingDate <= EndDate)

        {
            return true;
        }

        else
        {
            return false;
        }
    }

    // tjek om kampagnen gælder for den valgte service
    public bool IsThisCampaignValidForThisService(DateOnly bookingDate, Guid serviceId)
    {

       if (bookingDate == default)
        {
            throw new ArgumentException("bookingdato må ikke være tomt", nameof(bookingDate));
        }
       
        if (serviceId == Guid.Empty)
        {
            throw new ArgumentException("serviceId må ikke være tomt", nameof(serviceId));
        }

        bool appliesToService = _services.Any(s => s.ServiceId == serviceId);
        bool isActiveOnDate = IsCampaignActive(bookingDate);


        if (appliesToService == true && isActiveOnDate == true) 
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}
