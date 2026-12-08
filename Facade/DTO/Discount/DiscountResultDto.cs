using Domain.Enums;

namespace Facade.DTO.Discount;

/* Rabatresult for den bedste rabat som vises på bookingen */
public class DiscountResultDto
{
    public DiscountType Type { get; set; }
    public decimal DiscountAmount { get; set;  }
    public string Description { get; set; } = string.Empty;
}
