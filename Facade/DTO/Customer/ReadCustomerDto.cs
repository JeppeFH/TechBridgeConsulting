using Domain.Enums;

namespace Facade.DTO.Customer;

public class ReadCustomerDto
{
    public Guid CustomerId { get; set; }
    public int CustomerNumber { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public DateOnly FoundingDate { get; set; }
    public string CvrNumber { get; set; } = string.Empty;
    public string ContactPerson { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string Street { get; set; } = string.Empty;
    public string HouseNumber { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;

    public int CompletedBookings { get; set; }
    public LoyaltyLevelEnum LoyaltyLevel { get; set; }
}
