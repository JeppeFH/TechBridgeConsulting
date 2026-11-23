using System.Diagnostics.Contracts;
using Domain;
using Infrastructure.Interfaces2;
using Moq;
using UseCases;

namespace xUnitTestProject;

public class AddServiceUseCaseTests
{
    [Fact]
    public async Task Test1()
    {
        [ContractPublicPropertyName async Task ExecuteAsync_ValidInput_AddsServiceAndSevesChanges()
        {
            var mockRepo = new Mock<IServiceRepository>();

            var useCase = new AddServiceUseCase(mockRepo.Object);

            var serviceName = "EnServiceDerIkkeEksisterer";
            var hourlyRate = 1250m;
            var duration = 2.5m;


            var resultId = await useCase.ExecuteAsync(serviceName, hourlyRate, duration);


            Assert.NotEqual(Guid.Empty, resultId);

            mockRepo.Verify(mockRepo => mockRepo.AddAsync(It.Is<ServiceEntity2>(s => s.Servicename == serviceName && s.StandardHourlyRate == hourlyRate && s.StandardDuration == duration)), Times.Once);

            mockRepo.Verify(repo => repo.SaveChangesAsync(), Times.Once);

        }

    }
}
