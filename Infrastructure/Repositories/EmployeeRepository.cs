using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public EmployeeRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    /* Alle metoder er async, og returnere en Task. Await gør at programmet venter på databasen 
       uden at blokere serveren imens */
    public async Task<EmployeeEntity?> GetById(Guid employeeId)
    {
        /* CreateDbContext() laver en ny context til hver metode, using lukker den automatisk, når metoden er færdig så forbindelsen til databasen frigives. */  
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Employees
            .AsNoTracking()
            .Include(e => e.Competencies)
            .FirstOrDefaultAsync(e => e.EmployeeId == employeeId);
    }

    public async Task<List<EmployeeEntity>> GetAll()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Employees
            .AsNoTracking()
            .Include(e => e.Competencies)
            .OrderBy(e => e.Name.LastName)
            .ThenBy(e => e.Name.FirstName)
            .ToListAsync();
    }

    public async Task Add(EmployeeEntity employee)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        context.Employees.Add(employee);
        await context.SaveChangesAsync();
    }

    public async Task Update(EmployeeEntity employee)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();


        /* Henter den gemte medarbejder, contexten husker kompetencer.  */
        EmployeeEntity? existing = await context.Employees
            .Include(e => e.Competencies)
            .FirstOrDefaultAsync(e => e.EmployeeId == employee.EmployeeId);

        /* Hvis medarbejder ikke findes, (f.eks. slettet imens), stop opdatering */
        if (existing is null)
        {
            throw new InvalidOperationException("Medarbejderen findes ikke.");
        }

        /* Overfører de nye værdier fra medarbejder (employee) til existing */
        existing.ChangeName(employee.Name);
        existing.ChangeContactInfo(employee.ContactInfo);
        existing.ChangeExperienceLevel(employee.ExperienceLevel);
        existing.ChangeFreelancerStatus(employee.IsFreelancer);
        existing.ChangeCompetencies(employee.Competencies.Select(c => c.ServiceId));

        /* Context sammenligner existing med det den husker og gemmer kun forskellen  */
        await context.SaveChangesAsync();
    }
}
