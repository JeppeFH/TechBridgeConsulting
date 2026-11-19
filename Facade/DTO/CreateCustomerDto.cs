using System;
using System.Collections.Generic;
using System.Text;

namespace Facade.DTO
{
    public class CreateCustomerDto
    {
        public string CompanyName { get; set; }
        public DateOnly FoundingDate { get; set; }
        public string CvrNumber { get; set; }
        public string ContactPerson { get; set; }
        public string Email { get; set; }
        public string TelephoneNumber { get; set; }
        public string? Notes { get; set; }
        public string Street { get; set; }

        public string HouseNumber { get; set; }
        public string City { get; set; }
        public string PostalCode { get; set; }



    }
}
