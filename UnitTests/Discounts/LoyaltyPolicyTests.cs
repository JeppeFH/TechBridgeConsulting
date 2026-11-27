using Domain.Discounts.Loyalty;
using Domain.Enums;

namespace UnitTests.Discounts.Loyalty;

public class LoyaltyPolicyTests
{
    /* Niveau ud fra antal gennemførte bookinger (grænseværdier) */
    [Theory]
    [InlineData(0, LoyaltyLevelEnum.None)]
    [InlineData(4, LoyaltyLevelEnum.None)]
    [InlineData(5, LoyaltyLevelEnum.Bronze)]
    [InlineData(9, LoyaltyLevelEnum.Bronze)]
    [InlineData(10, LoyaltyLevelEnum.Silver)]
    [InlineData(19, LoyaltyLevelEnum.Silver)]
    [InlineData(20, LoyaltyLevelEnum.Gold)]
    [InlineData(50, LoyaltyLevelEnum.Gold)]
    public void When_GetLevel_With_CompletedBookings_Should_ReturnCorrectLevel(int completedBookings, LoyaltyLevelEnum expected)
    {
        // ACT
        LoyaltyLevelEnum level = LoyaltyPolicy.GetLevel(completedBookings);

        // ASSERT
        Assert.Equal(expected, level);
    }


    [Fact]
    public void When_GetLevel_With_NegativeBookings_ShouldThrow_ArgumentOutOfRangeException()
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => LoyaltyPolicy.GetLevel(-1));
    }


    /* Rabatsats for ydelser */
    [Theory]
    [InlineData(LoyaltyLevelEnum.None, 0)]
    [InlineData(LoyaltyLevelEnum.Bronze, 5)]
    [InlineData(LoyaltyLevelEnum.Silver, 10)]
    [InlineData(LoyaltyLevelEnum.Gold, 15)]
    public void When_GetServiceDiscountRate_Should_ReturnCorrectRate(LoyaltyLevelEnum level, int expectedPercent)
    {
        // ACT
        decimal rate = LoyaltyPolicy.GetServiceDiscountRate(level);

        // ASSERT
        Assert.Equal(expectedPercent / 100m, rate);
    }
}
