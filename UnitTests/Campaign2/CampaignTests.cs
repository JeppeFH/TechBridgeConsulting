using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Domain.Enums;

namespace UnitTests.Campaign2;

public class CampaignTests
{
    [Fact]
    // new campaign with valid data - Happy path
    public void NewCampaignWithValidData_ShouldCreateCampaign()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var name = "Test Campaign";
        var type = CampaignType.Seasonal;
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var discountPercentage = 10m;
        var serviceIds = new List<Guid> { Guid.NewGuid() };

        // Act
        var campaign = new CampaignEntity(campaignId, name, type, startDate, endDate, discountPercentage, serviceIds);

        // Assert
        Assert.Equal(campaignId, campaign.CampaignId);
        Assert.Equal(name, campaign.Name);
        Assert.Equal(type, campaign.Type);
        Assert.Equal(startDate, campaign.StartDate);
        Assert.Equal(endDate, campaign.EndDate);
        Assert.Equal(discountPercentage, campaign.DiscountPercentage);
        Assert.Equal(serviceIds.Count, campaign.Services.Count);
    }





    [Fact]
    // new campaign Guid with invalid data - unhappy path
    public void NewCampaignWithInvalidData_ShouldThrowArgumentException()
    {
        // Arrange
        var campaignId = Guid.Empty;
        var name = "Test Campaign";
        var type = CampaignType.Seasonal;
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var discountPercentage = 10m;
        var serviceIds = new List<Guid> { Guid.NewGuid() };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CampaignEntity(campaignId, name, type, startDate, endDate, discountPercentage, serviceIds));
    }


    [Fact]
    // new campaign GuidList with invalid data - unhappy path

    public void NewCampaignWithInvalidServiceIds_ShouldThrowArgumentException()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var name = "Test Campaign";
        var type = CampaignType.Seasonal;
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var discountPercentage = 10m;
        var serviceIds = new List<Guid>(); // Empty list
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CampaignEntity(campaignId, name, type, startDate, endDate, discountPercentage, serviceIds));
    }



    [Theory]
    [InlineData("", 0, 7, 10)]
    [InlineData("Test Campaign", 0, 7, -5)]
    [InlineData("Test Campaign", 10, 0, 10)]
    [InlineData("Test Campaign", 0, 7, 110)]
    public void NewCampaignWithInvalidData_ShouldThrowArgumentException2(string name, int startDayOffset, int endDayOffset, decimal discountPercentage)
    {
        // Arrange
        
        var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(startDayOffset));
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(endDayOffset));
        var serviceIds = new List<Guid> { Guid.NewGuid() };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CampaignEntity(Guid.NewGuid(), name, CampaignType.Seasonal, startDate, endDate, discountPercentage, serviceIds));
    }



    [Fact]

    // test invalid for kampagnetype
    public void NewCampaignWithInvalidType_ShouldThrowArgumentException()
    {
        // Arrange
        var campaignId = Guid.NewGuid();
        var name = "Test Campaign";
        var type = (CampaignType)999; // Invalid enum value
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var discountPercentage = 10m;
        var serviceIds = new List<Guid> { Guid.NewGuid() };
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new CampaignEntity(campaignId, name, type, startDate, endDate, discountPercentage, serviceIds));
    }


    [Fact]
    // test edit campaign with valid data - Happy path
    public void EditCampaignWithValidData_ShouldUpdateCampaign()
    {
        // Arrange
        var campaign = new CampaignEntity(Guid.NewGuid(), "Initial Campaign", CampaignType.Seasonal, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(7)), 10m, new List<Guid> { Guid.NewGuid() });
        var newName = "Updated Campaign";
        var newType = CampaignType.Entrepreneur;
        var newStartDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        var newEndDate = DateOnly.FromDateTime(DateTime.Today.AddDays(8));
        var newDiscountPercentage = 15m;
        var newServiceIds = new List<Guid> { Guid.NewGuid(), Guid.NewGuid() };
        // Act
        campaign.EditCampaign(newName, newType, newStartDate, newEndDate, newDiscountPercentage, newServiceIds);
        // Assert
        Assert.Equal(newName, campaign.Name);
        Assert.Equal(newType, campaign.Type);
        Assert.Equal(newStartDate, campaign.StartDate);
        Assert.Equal(newEndDate, campaign.EndDate);
        Assert.Equal(newDiscountPercentage, campaign.DiscountPercentage);
        Assert.Equal(newServiceIds.Count, campaign.Services.Count);
    }




    [Theory]
    // test invalid data for edit campaign

    [InlineData("", 0, 7, 10)]
    [InlineData("Test Campaign", 0, 7, -5)]
    [InlineData("Test Campaign", 10, 0, 10)]
    [InlineData("Test Campaign", 0, 7, 110)]

    public void EditCampaignWithInvalidData_ShouldThrowArgumentException(string name, int startDayOffset, int endDayOffset, decimal discountPercentage)
    {
        // Arrange
        var campaign = new CampaignEntity(Guid.NewGuid(), "Initial Campaign", CampaignType.Seasonal, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(7)), 10m, new List<Guid> { Guid.NewGuid() });
        var startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(startDayOffset));
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(endDayOffset));
        var serviceIds = new List<Guid> { Guid.NewGuid() };

        // Act & Assert
        Assert.Throws<ArgumentException>(() => campaign.EditCampaign(name, CampaignType.Seasonal, startDate, endDate, discountPercentage, serviceIds));
    }


    [Fact]
    // test valid for IsThisCampaignValidForThisService
    public void IsThisCampaignValidForThisService_ShouldReturnTrueForValidService()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var campaign = new CampaignEntity(Guid.NewGuid(), "Test Campaign", CampaignType.Seasonal, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(7)), 10m, new List<Guid> { serviceId });
        // Act
        var result = campaign.IsThisCampaignValidForThisService(DateOnly.FromDateTime(DateTime.Today), serviceId);
        // Assert
        Assert.True(result);
    }


    [Fact]
    // test invalid for IsThisCampaignValidForThisService
    public void IsThisCampaignValidForThisService_ShouldReturnFalseForInvalidService()
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var invalidServiceId = Guid.NewGuid();
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var campaign = new CampaignEntity(Guid.NewGuid(), "Test Campaign", CampaignType.Seasonal, DateOnly.FromDateTime(DateTime.Today), DateOnly.FromDateTime(DateTime.Today.AddDays(7)), 10m, new List<Guid> { serviceId });
        // Act
        var result = campaign.IsThisCampaignValidForThisService(DateOnly.FromDateTime(DateTime.Today), invalidServiceId);
        // Assert
        Assert.False(result);
    }

    [Theory]
    // test invalid for IsThisCampaignValidForThisService with invalid date or empty serviceId
    [InlineData(-1, 7, true)] // Before start date
    [InlineData(8, 15, true)] // After end date
    
    public void IsThisCampaignValidForThisService_ShouldReturnFalseForInvalidDateOrEmptyServiceId(int startDayOffset, int endDayOffset, bool isBeforeStartDate)
    {
        // Arrange
        var serviceId = Guid.NewGuid();
        var startDate = DateOnly.FromDateTime(DateTime.Today);
        var endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(7));
        var campaign = new CampaignEntity(Guid.NewGuid(), "Test Campaign", CampaignType.Seasonal, startDate, endDate, 10m, new List<Guid> { serviceId });
        var testDate = isBeforeStartDate ? DateOnly.FromDateTime(DateTime.Today.AddDays(startDayOffset)) : DateOnly.FromDateTime(DateTime.Today.AddDays(endDayOffset));
        // Act
        var result = campaign.IsThisCampaignValidForThisService(testDate, serviceId);
        // Assert
        Assert.False(result);
    }
}
