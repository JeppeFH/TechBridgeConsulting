using System.Diagnostics.Contracts;
using Domain;
using Infrastructure.Interfaces2;
using Moq;
using UseCases;
using Facade;
using Facade.Commands;
using Facade.DTO;
using Facade.Queries;
using Infrastructure;
using Infrastructure.Repositories;
using UseCases;

namespace xUnitTestProject;

public class ServiceTest
{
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

    var Service = new ServiceEntity2(expectedId, expectedName, expectedHourlyRate, expectedDuration, expectedServiceNumber);


    //Assert - tjekker at koden virker med korrekte indtastede data.
    Assert.Equal(expectedId, Service.Serviceid);
    Assert.Equal(expectedName, Service.Servicename);
    Assert.Equal(expectedHourlyRate, Service.StandardHourlyRate);
    Assert.Equal(expectedDuration, Service.StandardDuration);
    Assert.Equal(expectedServiceNumber, Service.ServiceNumber);
}



}



