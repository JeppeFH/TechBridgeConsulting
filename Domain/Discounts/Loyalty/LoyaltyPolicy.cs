using Domain.Enums;

namespace Domain.Discounts.Loyalty;

/* US11.1 stamkundeniveau og rabatsatser */
// Alle regler fra tabellen står ét sted så en ændring kun skal laves her.
// Klassen er static fordi den ikke indeholder data men kun forretningsregler.
public static class LoyaltyPolicy
{
    private const int BronzeLevel = 5;
    private const int SilverLevel = 10;
    private const int GoldLevel = 20;


    /* Finder niveauet ud fra antal gennemførte bookinger FØR den aktuelle booking */
    // Antallet hentes fra databasen (BookingRepository), som kun tæller bookinger med gennemført status.
    public static LoyaltyLevelEnum GetLevel(int completedBookings)
    {
        if (completedBookings < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(completedBookings), "Antal færdige bookinger kan ikke være negativt.");
        }

        if (completedBookings >= GoldLevel)
        {
            return LoyaltyLevelEnum.Gold;
        }

        if (completedBookings >= SilverLevel)
        {
            return LoyaltyLevelEnum.Silver;
        }

        if (completedBookings >= BronzeLevel)
        {
            return LoyaltyLevelEnum.Bronze;
        }

        return LoyaltyLevelEnum.None;
    }

    /* Rabat på ydelser */
    // _ => betyder alt andet, her fanger den en ugyldig enum-værdi
    public static decimal GetServiceDiscountRate(LoyaltyLevelEnum level)
    {
        return level switch
        {
            LoyaltyLevelEnum.None => 0.00m,
            LoyaltyLevelEnum.Bronze => 0.05m,
            LoyaltyLevelEnum.Silver => 0.10m,
            LoyaltyLevelEnum.Gold => 0.15m,
            _ => throw new ArgumentOutOfRangeException(nameof(level), "Ukendt stamkundeniveau.")
        };
    }
}
