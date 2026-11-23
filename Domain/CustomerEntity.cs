using Domain.Enums;
using Domain.ValueObjects.Customer;

namespace Domain
{
    //Aggregate Root
    public class CustomerEntity
    {
        public Guid Id { get; private set; }

        public int CustomerNumber { get; private set; }
        public string CompanyName { get; private set; } = null!;

        public DateOnly FoundingDate { get; private set; }

        public string CvrNumber { get; private set; } = null!;

        public string ContactPerson { get; private set; } = null!;

        public string Email { get; private set; } = null!;
        public string TelephoneNumber { get; private set; } = null!;

        public string? Notes { get; private set; }
        public CustomerAddressValueObject Address { get; private set; }
        public LoyaltyLevelEnum LoyaltyLevel { get; private set; }

        private CustomerEntity()
        {

        }

        public CustomerEntity(string companyName, DateOnly foundingDate, string cvrNumber, 
            string contactPerson, string email, string telephoneNumber, string? notes, 
            CustomerAddressValueObject address)
        {

            Id = Guid.NewGuid();
            ChangeCompanyName(companyName);
            ChangeFoundingDate(foundingDate);
            ChangeCvrNumber(cvrNumber);
            ChangeContactPerson(contactPerson);
            ChangeEmail(email);
            ChangeTelephoneNumber(telephoneNumber);
            Notes = notes;
            ChangeAddress(address);
            LoyaltyLevel = LoyaltyLevelEnum.None;
        }

        public void ChangeCompanyName(string companyName)
        {
            if (string.IsNullOrWhiteSpace(companyName))
            {
                throw new ArgumentException("Firmanavn skal udfyldes.", nameof(companyName));
            }

            CompanyName = companyName;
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

            ContactPerson = contactPerson;
        }

        public void ChangeEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email skal udfyldes.", nameof(email));
            }

            if (!email.Contains("@"))
            {
                throw new ArgumentException("Ugyldig email-adresse.", nameof(email));
            }

            Email = email;
        }

        public void ChangeTelephoneNumber(string telephoneNumber)
        {
            if (string.IsNullOrWhiteSpace(telephoneNumber))
            {
                throw new ArgumentException("Telefonnummer skal udfyldes.", nameof(telephoneNumber));
            }

            if (!telephoneNumber.All(char.IsDigit))
            {
                throw new ArgumentException("Telefonnummer må kun indeholde tal.", nameof(telephoneNumber));
            }

            if (telephoneNumber.Length != 8)
            {
                throw new ArgumentException("Telefonnummer skal indeholde 8 cifre.", nameof(telephoneNumber));
            }

            TelephoneNumber = telephoneNumber;
        }

        public void ChangeAddress(CustomerAddressValueObject address)
        {
            if (address == null)
            {
                throw new ArgumentNullException(nameof(address), "Adresse skal udfyldes.");
            }

            Address = address;
        }
    }
}
