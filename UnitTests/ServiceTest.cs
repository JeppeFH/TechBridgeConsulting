using System.Diagnostics.Contracts;
using Domain;
using Infrastructure.Interfaces;
using Moq;
using UseCases;
using Facade;
using Facade.Commands;
using Facade.DTO;
using Facade.Queries;
using Infrastructure;
using Infrastructure.Repositories;
using UseCases;

namespace UnitTests;

public class ServiceTest

{   //ServiceEntitetTest
    // HappyPath
    [Fact]
public void ServiceEntityTest_WithValidArguments()
{
        
    //Arrange - klargør data

    var expectedId = Guid.NewGuid();
    var expectedName = "Rådgivning";
    var expectedHourlyRate = 1111m;
    var expectedDuration = 2m;
    var expectedServiceNumber = 3;


    //Act - opret entitet

    var Service = new ServiceEntity(expectedId, expectedName, expectedHourlyRate, expectedDuration, expectedServiceNumber);


    //Assert - tjekker at koden virker med korrekte indtastede data.
    Assert.Equal(expectedId, Service.ServiceId);
    Assert.Equal(expectedName, Service.ServiceName);
    Assert.Equal(expectedHourlyRate, Service.StandardHourlyRate);
    Assert.Equal(expectedDuration, Service.StandardDuration);
    Assert.Equal(expectedServiceNumber, Service.ServiceNumber);
}







    //ServiceEntitetTest
    //Unhappy Path
    [Theory]
    [InlineData(" ", 1111, 3, 2)]
    [InlineData("Rådgivning", 0, 3, 2)]
    [InlineData("Rådgivning", 1111, 0, 2)]
    [InlineData("Rådgivning", 1111, 3, 0)]

    public void ServiceEntityTest_WithUnValidArguments(string name, decimal hourlyRate, decimal duration, int serviceNumber)
    {
        Assert.Throws<ArgumentException>(() => new ServiceEntity(Guid.NewGuid(), name, hourlyRate, duration, serviceNumber));
    }







    // guid unhappypath
    [Fact]
    public void GuidEmpty()
    {
        var EmptyId = Guid.Empty;

        Assert.Throws<ArgumentException>(() => new ServiceEntity(EmptyId, "Rådgivning", 111m, 3m, 2));
    }
    
}



