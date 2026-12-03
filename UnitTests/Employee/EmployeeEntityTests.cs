using Domain;
using Domain.Enums;
using Domain.ValueObjects.Employee;
using Domain.ValueObjects.Shared;

namespace UnitTests.Employee;

public class EmployeeEntityTests
{
    private static readonly Guid _softwareDevelopmentId = Guid.NewGuid();
    private static readonly Guid _systemArchitectureId = Guid.NewGuid();
    private static readonly Guid _cloudMigrationId = Guid.NewGuid();

    private static EmployeeEntity CreateEmployee(
        bool isFreelancer = false,
        ExperienceLevel experienceLevel = ExperienceLevel.Consultant,
        params Guid[] serviceIds)
    {
        Guid[] competencies = serviceIds.Length > 0 ? serviceIds : new Guid[] { _softwareDevelopmentId };

        return new EmployeeEntity(
            new VOEmployeeName("Jens", "Jensen"),
            new VOContactInfo("jens@techbridge.dk", "12345678"),
            isFreelancer,
            experienceLevel,
            competencies);
    }

    /* Oprettelse af medarbejder (test af constructor) */
    [Fact]
    public void When_CreateEmployee_With_ValidInput_Should_Pass()
    {
        // ACT
        EmployeeEntity employee = CreateEmployee();

        // ASSERT
        Assert.NotEqual(Guid.Empty, employee.EmployeeId);
        Assert.Equal("Jens Jensen", employee.Name.FullName);
        Assert.Single(employee.Competencies);
    }

    [Fact]
    public void When_CreateEmployee_With_NoCompetencies_ShouldThrow_ArgumentException()
    {
        // ARRANGE, ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => new EmployeeEntity(
            new VOEmployeeName("Jens", "Jensen"),
            new VOContactInfo("jens@techbridge.dk", null),
            false,
            ExperienceLevel.Junior,
            new List<Guid>()));
    }

    [Fact]
    public void When_SameServiceStoredTwice_Should_OnlyStoreItOnce()
    {
        // ACT
        EmployeeEntity employee = CreateEmployee(serviceIds: new Guid[] { _softwareDevelopmentId, _softwareDevelopmentId });

        // ASSERT
        Assert.Single(employee.Competencies);
    }

    /* Timepris */
    [Theory]
    [InlineData(ExperienceLevel.Junior, 1200, 1020)]
    [InlineData(ExperienceLevel.Consultant, 1200, 1200)]
    [InlineData(ExperienceLevel.Senior, 1200, 1440)]
    [InlineData(ExperienceLevel.ChiefConsultant, 1200, 1680)]
    [InlineData(ExperienceLevel.Junior, 1800, 1530)]
    public void When_CalculateHourlyRate_With_PermanentEmployee_ShouldUse_ExperienceFactor(ExperienceLevel level, int standardRate, int expected)
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(isFreelancer: false, experienceLevel: level);

        // ACT
        decimal hourlyRate = employee.CalculateHourlyRate(standardRate);

        // ASSERT
        Assert.Equal((decimal)expected, hourlyRate);
    }

    [Theory]
    [InlineData(ExperienceLevel.Junior)]
    [InlineData(ExperienceLevel.ChiefConsultant)]
    public void When_CalculateHourlyRate_With_Freelancer_AlwaysUses125(ExperienceLevel level)
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(isFreelancer: true, experienceLevel: level);

        // ACT
        decimal hourlyRate = employee.CalculateHourlyRate(1200m);

        // ASSERT
        Assert.Equal(1500m, hourlyRate);
    }

    [Fact]
    public void When_CalculateHourlyRate_HalfKrone_RoundsUp()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(experienceLevel: ExperienceLevel.Junior);

        // ACT
        decimal hourlyRate = employee.CalculateHourlyRate(1250m);

        // ASSERT
        Assert.Equal(1063m, hourlyRate);
    }

    [Fact]
    public void When_CalculateHourlyRate_With_ZeroStandardRate_ShouldThrow_ArgumentOutOfRangeException()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee();

        // ACT OG ASSERT
        Assert.Throws<ArgumentOutOfRangeException>(() => employee.CalculateHourlyRate(0m));
    }

    /* Kompetencer */
    [Fact]
    public void When_CanPerform_ServiceIsCompetency_ReturnsTrue()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(serviceIds: new Guid[] { _softwareDevelopmentId });

        // ACT OG ASSERT
        Assert.True(employee.CanPerform(_softwareDevelopmentId));
        Assert.False(employee.CanPerform(_cloudMigrationId));
    }

    [Fact]
    public void When_AddCompetency_NewService_EmployeeCanPerformIt()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(serviceIds: new Guid[] { _softwareDevelopmentId });

        // ACT
        employee.AddCompetency(_cloudMigrationId);

        // ASSERT
        Assert.True(employee.CanPerform(_cloudMigrationId));
        Assert.Equal(2, employee.Competencies.Count);
    }

    [Fact]
    public void When_RemoveCompetency_With_LastCompetency_ShouldThrow_InvalidOperationException()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(serviceIds: new Guid[] { _softwareDevelopmentId });

        // ACT OG ASSERT
        Assert.Throws<InvalidOperationException>(() => employee.RemoveCompetency(_softwareDevelopmentId));
    }

    [Fact]
    public void When_ChangeCompetencies_NewList_ReplacesOldCompetencies()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee(serviceIds: new Guid[] { _softwareDevelopmentId, _systemArchitectureId });

        // ACT
        employee.ChangeCompetencies(new Guid[] { _systemArchitectureId, _cloudMigrationId });

        // ASSERT
        Assert.False(employee.CanPerform(_softwareDevelopmentId));
        Assert.True(employee.CanPerform(_systemArchitectureId));
        Assert.True(employee.CanPerform(_cloudMigrationId));
        Assert.Equal(2, employee.Competencies.Count);
    }

    [Fact]
    public void When_ChangeCompetencies_EmptyList_ShouldThrow_ArgumentException()
    {
        // ARRANGE
        EmployeeEntity employee = CreateEmployee();

        // ACT OG ASSERT
        Assert.Throws<ArgumentException>(() => employee.ChangeCompetencies(new List<Guid>()));
    }
}
