using Domain;
using Domain.Enums;
using Facade.DTO.Employee;
using UnitTests.Employee.Fakes;
using UseCases.Commands.Employee;
using UseCases.Queries.Employee;

namespace UnitTests.Employee;

public class EmployeeUseCaseTests
{
    private static readonly Guid _softwareDevelopmentId = Guid.NewGuid();

    private static CreateEmployeeDto ValidCreateDto()
    {
        return new CreateEmployeeDto
        {
            FirstName = "Jens",
            LastName = "Jensen",
            Email = "jens@techbridge.dk",
            PhoneNumber = "12345678",
            IsFreelancer = false,
            ExperienceLevel = ExperienceLevel.Senior,
            ServiceIds = new List<Guid> { _softwareDevelopmentId }
        };
    }

   
    /* Oprettelse af medarbejder */
    [Fact]
    public async Task When_CreateEmployee_Has_ValidDto_SavesEmployeeAndReturnsId_Async()
    {
        // ARRANGE
        FakeEmployeeRepository repository = new FakeEmployeeRepository();
        CreateEmployeeUseCase useCase = new CreateEmployeeUseCase(repository);

        // ACT
        Guid employeeId = await useCase.Execute(ValidCreateDto());

        // ASSERT
        EmployeeEntity saved = Assert.Single(repository.Employees);
        Assert.Equal(employeeId, saved.EmployeeId);
        Assert.True(saved.CanPerform(_softwareDevelopmentId));
    }

    [Fact]
    public async Task When_CreateEmployee_Has_NoServices_ShouldThrow_ArgumentExceptionAndSaveNothing_Async()
    {
        // ARRANGE
        FakeEmployeeRepository repository = new FakeEmployeeRepository();
        CreateEmployeeUseCase useCase = new CreateEmployeeUseCase(repository);
        CreateEmployeeDto dto = ValidCreateDto();
        dto.ServiceIds = new List<Guid>();


        // ACT OG ASSERT
        await Assert.ThrowsAsync<ArgumentException>(() => useCase.Execute(dto));
        Assert.Empty(repository.Employees);
    }

   
    /* Opdatering af medarbejder */
    [Fact]
    public async Task When_UpdateEmployee_With_NewExperienceLevel_IsChangedAndSaved_Async()
    {
        // ARRANGE
        FakeEmployeeRepository repository = new FakeEmployeeRepository();
        Guid employeeId = await new CreateEmployeeUseCase(repository).Execute(ValidCreateDto());
        UpdateEmployeeUseCase useCase = new UpdateEmployeeUseCase(repository);

        UpdateEmployeeDto dto = new UpdateEmployeeDto
        {
            EmployeeId = employeeId,
            FirstName = "Jens",
            LastName = "Jensen",
            Email = "jens@techbridge.dk",
            PhoneNumber = "12345678",
            IsFreelancer = false,
            ExperienceLevel = ExperienceLevel.ChiefConsultant,
            ServiceIds = new List<Guid> { _softwareDevelopmentId }
        };

        // ACT
        await useCase.Execute(dto);

        // ASSERT
        Assert.Equal(ExperienceLevel.ChiefConsultant, repository.Employees[0].ExperienceLevel);
        Assert.Equal(1, repository.UpdateCount);
    }


    [Fact]
    public async Task When_UpdateEmployee_Has_UnknownId_ShouldThrow_InvalidOperationException_Async()
    {
        // ARRANGE
        FakeEmployeeRepository repository = new FakeEmployeeRepository();
        UpdateEmployeeUseCase useCase = new UpdateEmployeeUseCase(repository);
        UpdateEmployeeDto dto = new UpdateEmployeeDto { EmployeeId = Guid.NewGuid() };

        // ACT OG ASSERT
        await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.Execute(dto));
    }

    
    /* Queries */
    [Fact]
    public async Task When_GetEmployeeById_Of_ExistingEmployee_Should_ReturnDto_Async()
    {
        // ARRANGE

        // A - Opretter falsk repository
        FakeEmployeeRepository repository = new FakeEmployeeRepository();

        // A - Der oprettes en falsk medarbejder i repo
        Guid employeeId = await new CreateEmployeeUseCase(repository).Execute(ValidCreateDto());

        // A- Query får samme repository, så den kan se medarbejder
        GetEmployeeByIdQuery query = new GetEmployeeByIdQuery(repository);


        // ACT - det der testes, query kalder repo med medarbejder
        ReadEmployeeDto? dto = await query.Execute(employeeId);

        // ASSERT - Tjekker resultatet
        Assert.NotNull(dto);
        Assert.Equal("Jens Jensen", dto.FullName);
        Assert.Contains(_softwareDevelopmentId, dto.ServiceIds);
    }

    [Fact]
    public async Task When_GetEmployeeById_Is_UnknownId_ReturnsNull_Async()
    {
        // ARRANGE
        GetEmployeeByIdQuery query = new GetEmployeeByIdQuery(new FakeEmployeeRepository());

        // ACT
        ReadEmployeeDto? dto = await query.Execute(Guid.NewGuid());

        // ASSERT
        Assert.Null(dto);
    }
}
