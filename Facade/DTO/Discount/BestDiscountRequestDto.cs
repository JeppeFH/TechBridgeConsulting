namespace Facade.DTO.Discount;

/* Det rabatberegneren skal vide om bookingen */
public class BestDiscountRequestDto
{
   public Guid CustomerId { get; set; }
    public DateOnly BookingDate { get; set; }
    public List<DiscountLineDto> Lines { get; set; } = new List<DiscountLineDto>();

}
