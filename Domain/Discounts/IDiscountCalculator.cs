namespace Domain.Discounts;

/* Fælles interface for stamkunderabat og kampagnerabat */
public interface IDiscountCalculator
{
    DiscountCandidate? CalculateAsync(DiscountContext context);
}
