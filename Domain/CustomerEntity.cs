using Domain.Enums;
using Domain.ValueObjects;

namespace Domain
{
    //Aggregate Root
    public class CustomerEntity
    {
        public Guid Id { get; private set; }
        public string CompanyName { get; private set; }

        public DateOnly FoundingDate { get; private set; }

        public string CvrNumber { get; private set; }

        public string ContactPerson { get; private set; }

        public string Email { get; private set; }
        public string TelephoneNumber { get; private set; }

        public string? Notes { get; private set; }
        public CustomerAddressValueObject Address { get; private set; }
        public RegularCustomerLevelEnum RegularCustomerLevel { get; private set; }

        //Beregnet property, der returnerer true, hvis RegularCustomerLevel ikke er "Nothing"
        public bool IsRegularCustomer => RegularCustomerLevel != RegularCustomerLevelEnum.Nothing;

        public CustomerEntity(string companyName, DateOnly foundingDate, string cvrNumber, 
            string contactPerson, string email, string telephoneNumber, string? notes, 
            CustomerAddressValueObject address)
        {

            if (string.IsNullOrWhiteSpace(companyName))
            {
                throw new ArgumentException("Firmanavn skal udfyldes.", nameof(companyName));
            }

            if (foundingDate == default)
            {
                throw new ArgumentException("Etableringsdato skal udfyldes.", nameof(foundingDate));
            }

            if (foundingDate > DateOnly.FromDateTime(DateTime.Now))
            {
                throw new ArgumentException("Etableringsdato kan ikke være i fremtiden.", nameof(foundingDate));
            }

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

            if (string.IsNullOrWhiteSpace(contactPerson))
            {
                throw new ArgumentException("Kontaktperson skal udfyldes.", nameof(contactPerson));
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                throw new ArgumentException("Email skal udfyldes.", nameof(email));
            }

            if (!email.Contains("@"))
            {
                throw new ArgumentException("Ugyldig email-adresse.", nameof(email));
            }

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

            if (address == null)
            {
                throw new ArgumentNullException(nameof(address), "Adresse skal udfyldes.");
            }

            Id = Guid.NewGuid();
            CompanyName = companyName;
            FoundingDate = foundingDate;
            CvrNumber = cvrNumber;
            ContactPerson = contactPerson;
            Email = email;
            TelephoneNumber = telephoneNumber;
            Notes = notes;
            Address = address;
            RegularCustomerLevel = RegularCustomerLevelEnum.Nothing;
        }
    }
}
