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

    public void ServiceEntityTest_WithInValidArguments(string name, decimal hourlyRate, decimal duration, int serviceNumber)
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





    // Edit Service HappyPath
    [Fact]
    public void EditServiceEntityTest_WithValidArguments()
    {

        //Arrange - klargør data

        var OriginalId = Guid.NewGuid();
        var service = new ServiceEntity(OriginalId, "Rådgivning", 1111m, 2, 3);

        var NewName = "MereRådgivning";
        var NewHourlyRate = 1112;
        var NewDuration = 5;
        var NewServiceNumber = 4;


        //Act - opret entitet

        service.EditService(NewName, NewHourlyRate, NewDuration, NewServiceNumber);


        //Assert - tjekker at koden virker med korrekte indtastede data.
        Assert.Equal(OriginalId, service.ServiceId);
        Assert.Equal(NewName, service.ServiceName);
        Assert.Equal(NewHourlyRate, service.StandardHourlyRate);
        Assert.Equal(NewDuration, service.StandardDuration);
        Assert.Equal(NewServiceNumber, service.ServiceNumber);


    }




    // UnhappePath EditService

    [Theory]
    [InlineData("rådgivning2", 1112, 5, 0)]
    [InlineData("rådgivning2", 1112, 0, 7)]
    [InlineData("rådgivning2", 0, 5, 7)]
    [InlineData(" ", 1112,5, 7)]
    public void EditServiceEntityTest_WithNoValidArguments(string newName, decimal newHourlyRate, decimal newDuration, int newServiceNumber)
    {

        // Arrange - klargør data
        var service = new ServiceEntity(Guid.NewGuid(), "Rådgivning", 1111m, 2m, 3);

        // Act 
         {
        Assert.Throws<ArgumentException>(() => service.EditService(newName, newHourlyRate, newDuration, newServiceNumber));
         }

    }
}



