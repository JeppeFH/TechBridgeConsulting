using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;
using Domain.Enums;

namespace Domain;

public class CampaignEntity
{
    public Guid CampaignId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public CampaignType Type { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    private readonly List<CampaignService> _services = new List<CampaignService>();
    public IReadOnlyCollection<CampaignService> Services => _services.AsReadOnly();  




    private CampaignEntity()
    {
    }

    public CampaignEntity(Guid campaignId, string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {
        if (campaignId == Guid.Empty)
        {
            throw new ArgumentException("campaignID må ikke være tomt");
        }


        ArgumentExceptions(name, type, startDate, endDate, discountPercentage, serviceIds);

        CampaignId = campaignId;
        Name = name;
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;
        _services.Clear();

        foreach (Guid id in serviceIds)
        {
            _services.Add(new CampaignService(campaignId, id));
        }

    }


    public void EditCampaign(string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {
        ArgumentExceptions(name, type, startDate, endDate, discountPercentage, serviceIds);

        Name = name;
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;
        _services.Clear();

        foreach (Guid id in serviceIds)
        {
            _services.Add(new CampaignService(CampaignId, id));
        }


    }


    public void ArgumentExceptions(string name, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {

        if (string.IsNullOrEmpty(name))
        {
            throw new ArgumentException("kampagnen skal have et navn");
        }
        if (!Enum.IsDefined(type))
        {
            throw new ArgumentException("typen skal være en sæson");
        }

        if (startDate == default)
        {
            throw new ArgumentException("Startdato skal angives");
        }

        if (endDate == default)
        {
            throw new ArgumentException("slutdato skal angives");
        }

        if (endDate < startDate)
        {
            throw new ArgumentException("slutdato skal ligge efter startdatoen");
        }

        if (discountPercentage <= 0 || discountPercentage > 100)
        {
            throw new ArgumentException("kampagne rabatten må ikke være 0 eller over 100% ");
        }

        if (serviceIds is null || serviceIds.Count == 0)
        {
            throw new ArgumentException("enten findes listen ikke, eller også er den tom");
        }
    }



    public  bool IsCampaignActive()
    {
        DateOnly today = DateOnly.FromDateTime(DateTime.Today);

        if (today >= StartDate && today <= EndDate)

        {
            return true;
        }

        else
        {
            return false;
        }
        
    }

    // tjek om kampagnen gælder for den valgte service
    public bool IsThisCamapaignValidForThisService(DateOnly bookingDato, Guid serviceId)
    {

       if (bookingDato == default)
        {
            throw new ArgumentException("bookingDato må ikke være tomt");
        }
       
        if (serviceId == Guid.Empty)
        {
            throw new ArgumentException("serviceId må ikke være tomt");
        }


        bool appliesToService = _services.Any(s => s.ServiceId == serviceId);
        bool isActiveOnDate = bookingDato >= StartDate && bookingDato <= EndDate;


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
