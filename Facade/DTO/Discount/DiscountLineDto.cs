namespace Facade.DTO.Discount;

/* En ydelseslinje på bookingen. Beløbet beregnes af bookingdelen. */
public class DiscountLineDto
{
    public Guid ServiceId { get; set; }
    public decimal LineAmount { get; set; }
}
