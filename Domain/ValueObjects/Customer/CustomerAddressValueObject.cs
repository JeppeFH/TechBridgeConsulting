namespace Domain.ValueObjects.Customer
{
    public record CustomerAddressValueObject
    {
        public string Street { get; } = null!;

        public string HouseNumber { get; } = null!;

        public string PostalCode { get; } = null!;

        public string City { get; } = null!;

        private CustomerAddressValueObject()
        {

        }

        public CustomerAddressValueObject(string street, string houseNumber, string postalCode, string city)
        {

            if (string.IsNullOrWhiteSpace(street))
            {
                throw new ArgumentException("Vejnavn skal udfyldes.", nameof(street));
            }
                
            if (string.IsNullOrWhiteSpace(houseNumber))
            {
                throw new ArgumentException("Husnummer skal udfyldes.", nameof(houseNumber));
            }


            if (string.IsNullOrWhiteSpace(postalCode))
            {
                throw new ArgumentException("Postnummer skal udfyldes.", nameof(postalCode));
            }

            if (postalCode.Length != 4)
            {
                throw new ArgumentException("Postnummer skal indeholde 4 cifre.", nameof(postalCode));
            }

            foreach (char c in postalCode)
            {
                if (c < '0' || c > '9')
                {
                    throw new ArgumentException("Postnummer må kun indeholde tal.", nameof(postalCode));
                }
            }


            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("By skal udfyldes.", nameof(city));
            }

            Street = street;
            HouseNumber = houseNumber;
            PostalCode = postalCode;
            City = city;

            }
        }
    }
