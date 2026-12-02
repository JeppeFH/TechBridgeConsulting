using Domain.Enums;


namespace Domain.Discounts.Loyalty;

/* Beregner af stamkunderabatter på bookingens ydelsessum */
public class LoyaltyDiscountCalculator : IDiscountCalculator
{
    public DiscountCandidate? Calculate(DiscountContext context)
    {
        ArgumentNullException.ThrowIfNull(context);

        LoyaltyLevelEnum level = LoyaltyPolicy.GetLevel(context.CompletedBookingsBefore);
        decimal rate = LoyaltyPolicy.GetServiceDiscountRate(level);

        /* Ingen stamkunderabat hvis kunden ikke har et niveau endnu */
        if (rate == 0 )
        {
            return null;
        }

        /* Rabatbeløbet afrundet til hele krone */
        decimal discountAmount = Math.Round(context.ServiceSum * rate, 2, MidpointRounding.AwayFromZero);

        return new DiscountCandidate(DiscountType.Loyalty, $"Stamkunderabat {level} ({rate * 100:0}%)",  discountAmount);

    }
}
