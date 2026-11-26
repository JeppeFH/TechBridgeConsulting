using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class CustomerRepository : ICustomerRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public CustomerRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    /* Alle metoder er async, og returnere en Task. Await gør at programmet venter på databasen 
       uden at blokere serveren imens */
    public async Task<CustomerEntity?> GetById(Guid CustomerId)
    {
        /* CreateDbContext() laver en ny context til hver metode, 
         using lukker den automatisk, når metoden er færdig så forbindelsen til databasen frigives. */
        using AppDbContext context = _contextFactory.CreateDbContext();
        return await context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == CustomerId);
    }

    public async Task<List<CustomerEntity>> GetAll()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();
        return await context.Customers
            .AsNoTracking()
            .OrderBy(c => c.CompanyName)
            .ToListAsync();
    }

    public async Task Add(CustomerEntity customer)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();
        context.Customers.Add(customer);
        await context.SaveChangesAsync();
    }

    public async Task Update(CustomerEntity customer)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();
        /* Henter den gemte kunde, contexten husker adressen.  */
        CustomerEntity? existing = await context.Customers
            .Include(c => c.Address)
            .FirstOrDefaultAsync(c => c.Id == customer.Id);
        /* Hvis kunde ikke findes, (f.eks. slettet imens), stop opdatering */
        if (existing is null)
        {
            throw new InvalidOperationException("Kunden findes ikke.");
        }
        /* Overfører de nye værdier fra kunde (customer) til existing */
        existing.ChangeCompanyName(customer.CompanyName);
        existing.ChangeFoundingDate(customer.FoundingDate);
        existing.ChangeCvrNumber(customer.CvrNumber);
        existing.ChangeContactPerson(customer.ContactPerson);
        existing.ChangeEmail(customer.Email);
        existing.ChangeTelephoneNumber(customer.TelephoneNumber);
        existing.ChangeNotes(customer.Notes);
        existing.ChangeAddress(customer.Address);
        /* Context sammenligner existing med det den husker og gemmer kun forskellen  */
        await context.SaveChangesAsync();
    }



  
    
}
