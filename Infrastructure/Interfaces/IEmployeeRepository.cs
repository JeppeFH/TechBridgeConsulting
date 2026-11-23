using Domain;

namespace Infrastructure.Interfaces;

/* Hver metode gemmer deres egne ændringer (MADR-0003, en DbContext pr. operation) */
public interface IEmployeeRepository
{
    Task<EmployeeEntity?> GetById(Guid employeeId);
    Task<List<EmployeeEntity>> GetAll();
    Task Add(EmployeeEntity employee);
    Task Update(EmployeeEntity employee);
}
