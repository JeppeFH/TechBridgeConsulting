using Domain.Enums;

namespace Domain.Discounts;

/* Et rabatforslag/kandidat fra én beregner. DiscountResult vælger den kandidat der giver bedst rabat */
// Den er en record fordi forslag aldrig kan ændres når det først er lavet.
public record DiscountCandidate
{
    public DiscountType Type { get; }
    public string Description { get; } = string.Empty;
    public decimal DiscountAmount { get; }

    public DiscountCandidate(DiscountType type, string description, decimal discountAmount)
    {

        if (string.IsNullOrWhiteSpace (description))
        {
            throw new ArgumentException("Rabatten skal have en beskrivelse", nameof(description));
        }

        if (discountAmount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(discountAmount), "Rabatbeløbet kan ikke være negativt.");
        }

        Type = type;
        Description = description;
        DiscountAmount = discountAmount;
    }

}
