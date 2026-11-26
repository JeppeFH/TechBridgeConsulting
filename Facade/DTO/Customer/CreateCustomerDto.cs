namespace Facade.DTO.Customer
{
    public class CreateCustomerDto
    {
        public string CompanyName { get; set; } = null!;
        public DateOnly FoundingDate { get; set; }
        public string CvrNumber { get; set; } = null!;
        public string ContactPerson { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string TelephoneNumber { get; set; } = null!;
        public string? Notes { get; set; }
        public string Street { get; set; } = null!;

        public string HouseNumber { get; set; } = null!;
        public string City { get; set; } = null!;
        public string PostalCode { get; set; } = null!;



    }
}
