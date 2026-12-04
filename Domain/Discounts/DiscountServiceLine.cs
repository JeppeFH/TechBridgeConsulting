namespace Domain.Discounts;

/* En ydelseslinje på bookingen, som rabatberegneren skal bruge */
public record DiscountServiceLine
{
    public Guid ServiceId { get; }
    public decimal LineAmount { get; }

    public DiscountServiceLine(Guid serviceId, decimal lineAmount)
    {
        if (lineAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(lineAmount), "Linjebeløbet kan ikke være negativt.");
        }

        ServiceId = serviceId;
        LineAmount = lineAmount;
    }
}
