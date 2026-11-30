using Domain;
using Infrastructure.Interfaces;

namespace UnitTests.Employee.Fakes;

/* Falsk repository til EmployeeUseCaseTests */
// Gemmer i en liste i stedet for i en database, så use case kan testes uden SQL Server.
// Det virker fordi use cases kun kender til interfacet IEmployeeRepository.
// Dermed tester vi D i SOLID for Dependency Inversion.
public class FakeEmployeeRepository : IEmployeeRepository
{
    public List<EmployeeEntity> Employees { get; } = new List<EmployeeEntity>();

    public int UpdateCount { get; private set; }

    public Task<EmployeeEntity?> GetById(Guid employeeId)
    {
        EmployeeEntity? employee = Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
        return Task.FromResult(employee);
    }

    public Task<List<EmployeeEntity>> GetAll()
    {
        return Task.FromResult(Employees.ToList());
    }

    public Task Add(EmployeeEntity employee)
    {
        Employees.Add(employee);
        return Task.CompletedTask;
    }

    public Task Update(EmployeeEntity employee)
    {
        UpdateCount++;
        return Task.CompletedTask;
    }
}
