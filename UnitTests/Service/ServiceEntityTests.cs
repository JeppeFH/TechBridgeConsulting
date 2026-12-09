using Domain;

namespace UnitTests.Service;

public class ServiceEntityTests
{

    [Fact]
    public void When_CreateService_With_ValidInput_Should_Pass()
    {
        // ACT
        ServiceEntity service = new ServiceEntity("Rådgivning", 1200m, 7.5m);

        // ASSERT
        Assert.NotEqual(Guid.Empty, service.ServiceId);
        Assert.Equal("Rådgivning", service.ServiceName);
        Assert.Equal(1200m, service.StandardHourlyRate);
        Assert.Equal(7.5m, service.StandardDuration);
    }


    /* Valideringen ligger kun i EditService, men testene godkendes, hvilket viser at constructor alligevel
       kaster fejl, fordi den kalder EditService */
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void When_CreateService_With_EmptyName_ShouldThrow_ArgumentException(string name)
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new ServiceEntity(name, 1200m, 7.5m));
    }

    [Fact]
    public void When_CreateService_With_SpacesAroundName_Should_TrimName()
    {
        // ACT
        ServiceEntity service = new ServiceEntity("  Rådgivning ", 1200m, 7.5m);

        // ASSERT
        Assert.Equal("Rådgivning", service.ServiceName);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void When_CreateService_With_ZeroOrNegativeRateOrDuration_ShouldThrow_ArgumentOutOfRangeException(int hourlyRate) // InlineData kan ikke indeholde decimal, derfor bruges int som parameter 
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => new ServiceEntity("Rådgivning", hourlyRate, 7.5m));
    }


    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-1)]
    public void When_CreateService_With_DurationOtherThan7_5_ShouldThrow_ArgumentOutOfRangeException(int duration)
    {
        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => new ServiceEntity("Rådgivning", 1200m, duration));
    }


    /* Redigering af ydelse */
    [Fact]
    public void When_EditService_With_ValidInput_Should_UpdateValues()
    {
        // ARRANGE
        ServiceEntity service = new ServiceEntity("Rådgivning", 1200m, 7.5m);
        Guid originalId = service.ServiceId;

        // ACT
        service.EditService("Systemarkitektur", 1500m, 7.5m);

        // ASSERT
        Assert.Equal(originalId, service.ServiceId);
        Assert.Equal("Systemarkitektur", service.ServiceName);
        Assert.Equal(1500m, service.StandardHourlyRate);
        Assert.Equal(7.5m, service.StandardDuration);
    }


    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void When_EditService_With_EmptyName_ShouldThrow_ArgumentException(string name)
    {
        // ARRANGE
        ServiceEntity service = new ServiceEntity("Rådgivning", 1200m, 7.5m);

        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => service.EditService(name, 1200m, 7.5m));
    }


    [Theory]
    [InlineData(0, 7)]
    [InlineData(1200, 0)]
    public void When_EditService_With_ZeroRateOrDuration_ShouldThrow_ArgumentOutOfRangeException(int hourlyRate, int duration)
    {
        // ARRANGE
        ServiceEntity service = new ServiceEntity("Rådgivning", 1200m, 7.5m);

        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => service.EditService("Rådgivning", hourlyRate, duration));
    }
}
