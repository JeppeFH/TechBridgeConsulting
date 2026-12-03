using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Domain.Discounts.Campaign;
using Domain.Enums;
using Facade.DTO.Campaign;
using Facade.DTO.Discount;
using Domain.Discounts;

namespace UnitTests.Discounts;

public class CampaignDiscountCalculatorTest
{
    [Fact]
    // Happy path test - Kampagne.
    public void Calculate_WithValidCampaign_ReturnsDiscountCandidate()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var campaigns = new List<CampaignEntity>
        {
            new CampaignEntity
            (
                Guid.NewGuid(),
                "Test Campaign",
                CampaignType.Seasonal,
                today.AddDays(-1),
                today.AddDays(7),
                10m,
                new List<Guid> { serviceId }
            )
        };

        var calculator = new CampaignDiscountCalculator(campaigns);
        var context = new DiscountContext(today, 0, new List<DiscountServiceLine>
        {
            new DiscountServiceLine(serviceId, 100m)
        });

        // Act
        var result = calculator.CalculateAsync(context);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DiscountType.Campaign, result.Type);
        Assert.Equal("Test Campaign", result.Description);
        Assert.Equal(10m, result.DiscountAmount);
    }


    [Fact]
    // returnerer null hvis ingen kampagner er gyldige for den aktuelle booking.
    public void Calculate_WithNoValidCampaigns_ReturnsNull()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var today = DateOnly.FromDateTime(DateTime.Today);
        var campaigns = new List<CampaignEntity>
        {
            // No valid campaigns for the current date
        };

        var calculator = new CampaignDiscountCalculator(campaigns);
        var context = new DiscountContext(today, 0, new List<DiscountServiceLine>
        {
            new DiscountServiceLine(serviceId, 100m)
        });

        // Act
        var result = calculator.CalculateAsync(context);

        // Assert
        Assert.Null(result);
    }

}
