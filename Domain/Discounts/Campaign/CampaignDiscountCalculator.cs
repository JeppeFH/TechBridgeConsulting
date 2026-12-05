using Domain.Enums;

namespace Domain.Discounts.Campaign;

/* Beregner af kampagnerabatter */
// Implementer IDiscountCalculator interfacet for at systemet kan udvælge den rigtige rabatberegner 
public class CampaignDiscountCalculator : IDiscountCalculator
{
    // Gemmer en liste af kampagner, som skal bruges til at beregne rabatten
    private readonly IReadOnlyList<CampaignEntity> _campaigns;


    // Konstruktor, modtager en liste af kampagner og gemmer dem i _campaigns
    public CampaignDiscountCalculator(IEnumerable<CampaignEntity> campaigns)
    {
        ArgumentNullException.ThrowIfNull(campaigns); // sikrer listen ikke er null
        _campaigns = campaigns.ToList(); // kopi af listen så den ikke kan ændres udefra mens beregningen foregår.
    }


    // metoden fra IDiscountCalculator. beregner rabbetten ud fra bookingens data.
    public DiscountCandidate? CalculateAsync(DiscountContext context)
    {
        DiscountCandidate? best = null;
        
        ArgumentNullException.ThrowIfNull(context); // rabatdata må ikke være null.

        foreach (var campaign in _campaigns)
        {
            decimal Sum = 0m;

            foreach (DiscountServiceLine line in context.ServiceLines)
            {
                if (campaign.IsThisCampaignValidForThisService(context.BookingDate, line.ServiceId))
                {
                    Sum += line.LineAmount;
                }
            }

            if (Sum <= 0)
            {
                continue;
            }
           

            decimal discountAmount = Math.Round(Sum * (campaign.DiscountPercentage / 100m), 2, MidpointRounding.AwayFromZero);

            /* Gem kun kampagnen hvis den giver større rabat end den bedste indtil nu */
            if (best is null || discountAmount > best.DiscountAmount)
            {
                best = new DiscountCandidate(DiscountType.Campaign, campaign.Name, discountAmount);
            }
        }
            return best;
    }
}
