namespace Facade.DTO.Customer;

public class CreateCustomerDto
{
    public string CompanyName { get; set; } = string.Empty;
    public DateOnly FoundingDate { get; set; }
    public string CvrNumber { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string TelephoneNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Street { get; set; } = string.Empty;

    public string HouseNumber { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
}
