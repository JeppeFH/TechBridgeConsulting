using Domain.ValueObjects.Shared;
using Domain.ValueObjects.Customer;

namespace Domain;
public class CustomerEntity
{
    public Guid CustomerId { get; private set; }
    public int CustomerNumber { get; private set; }
    public string CompanyName { get; private set; } = null!;
    public DateOnly FoundingDate { get; private set; }
    public string CvrNumber { get; private set; } = null!;
    public string ContactPerson { get; private set; } = null!;
    public VOContactInfo ContactInfo { get; private set; } = null!;
    public VOCustomerAddress Address { get; private set; } = null!;
    public string? Notes { get; private set; } = null!;

    private CustomerEntity() { }

    public CustomerEntity(string companyName, DateOnly foundingDate, string cvrNumber, 
        string contactPerson, VOContactInfo contactInfo, string? notes, 
        VOCustomerAddress address)
    {

        CustomerId = Guid.NewGuid();
        ChangeCompanyName(companyName);
        ChangeFoundingDate(foundingDate);
        ChangeCvrNumber(cvrNumber);
        ChangeContactPerson(contactPerson);
        ChangeContactInfo(contactInfo);
        ChangeNotes(notes);
        ChangeAddress(address);
    }

    public void ChangeCompanyName(string companyName)
    {
        if (string.IsNullOrWhiteSpace(companyName))
        {
            throw new ArgumentException("Firmanavn skal udfyldes.", nameof(companyName));
        }

        CompanyName = companyName.Trim();
    }

    public void ChangeFoundingDate(DateOnly foundingDate)
    {
        if (foundingDate == default)
        {
            throw new ArgumentException("Etableringsdato skal udfyldes.", nameof(foundingDate));
        }

        if (foundingDate > DateOnly.FromDateTime(DateTime.Now))
        {
            throw new ArgumentException("Etableringsdato kan ikke være i fremtiden.", nameof(foundingDate));
        }

        FoundingDate = foundingDate;
    }

    public void ChangeCvrNumber(string cvrNumber)
    {
        if (string.IsNullOrWhiteSpace(cvrNumber))
        {
            throw new ArgumentException("CVR-nummer skal udfyldes.", nameof(cvrNumber));
        }

        cvrNumber = cvrNumber.Trim();

        if (cvrNumber.Length != 8)
        {
            throw new ArgumentException("CVR-nummer skal indeholde 8 cifre.", nameof(cvrNumber));
        }

        if (!cvrNumber.All(char.IsDigit))
        {
            throw new ArgumentException("CVR-nummer må kun indeholde tal.", nameof(cvrNumber));
        }

        CvrNumber = cvrNumber;
    }

    public void ChangeContactPerson(string contactPerson)
    {
        if (string.IsNullOrWhiteSpace(contactPerson))
        {
            throw new ArgumentException("Kontaktperson skal udfyldes.", nameof(contactPerson));
        }

        ContactPerson = contactPerson.Trim();
    }

    public void ChangeContactInfo(VOContactInfo contactInfo)
    {
        ArgumentNullException.ThrowIfNull(contactInfo);
        ContactInfo = contactInfo;
    } 

    public void ChangeNotes(string? notes)
    {
        Notes = string.IsNullOrWhiteSpace(notes)
            ? null : notes.Trim();
    }

    public void ChangeAddress(VOCustomerAddress address)
    {
        if (address == null)
        {
            throw new ArgumentNullException(nameof(address), "Adresse skal udfyldes.");
        }

        Address = address;
    }
}
