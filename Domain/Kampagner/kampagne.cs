using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Dynamic;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography;
using System.Text;

namespace Domain.Kampagner;

public class Kampagne
{
    public Guid KampagneId { get; private set; }
    public CampaignType Type { get; private set; }
    public DateOnly StartDate { get; private set; }
    public DateOnly EndDate { get; private set; }
    public decimal DiscountPercentage { get; private set; }
    public List<Guid> ServiceIds { get; private set; } = new();


    private Kampagne()
    {
    }

    public Kampagne(Guid kampagneId, CampaignType type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {
        if (kampagneId == Guid.Empty)
        {
            throw new ArgumentException("kampagneID må ikke være tomt");
        }

        ArgumentExceptions(type, startDate, endDate, discountPercentage, serviceIds);

        KampagneId = kampagneId;
        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;
        ServiceIds = serviceIds;
        

    }


    public void EditCampaign(string type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {
        ArgumentExceptions(type, startDate, endDate, discountPercentage, serviceIds);

        Type = type;
        StartDate = startDate;
        EndDate = endDate;
        DiscountPercentage = discountPercentage;
        ServiceIds = serviceIds;

    }


    public void ArgumentExceptions(string type, DateOnly startDate, DateOnly endDate, decimal discountPercentage, List<Guid> serviceIds)
    {

        if (type != Type)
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

    public bool IsThisCamapaignValidForThisService()
    {
        if (Kampagne.IsActiveOn(bookingDato) && Kampagne.AplliesToService(valgtServiceId))
        {
            return
        }
    }

}
