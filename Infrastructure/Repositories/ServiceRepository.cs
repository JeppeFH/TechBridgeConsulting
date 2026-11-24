using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;



namespace Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        //værktøjet: EF Cores DbContext injiceres via konstruktøren
        private readonly  IDbContextFactory<AppDbContext> _contextFactory;

        public ServiceRepository(IDbContextFactory<AppDbContext> dbContext)
        {
            _contextFactory = dbContext;
        }

        // 2. Hent en entitet via ID
        public async Task<ServiceEntity?> GetByIdAsync(Guid id)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            return await context.Services.FindAsync(id);
            
        }

        // 3. Tilføj ny entitet
        public async Task AddAsync(ServiceEntity service)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            await context.Services.AddAsync(service);
            await context.SaveChangesAsync();
        }

        // 4. Gem ændringer i databasen
        public async Task UpdateAsync(ServiceEntity service)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();

            context.Services.Update(service);

            await context.SaveChangesAsync();
        }

        //hent entitet gennem servicenumber
        public async Task<ServiceEntity?> GetByServiceNumberAsync(int serviceNumber)
        {
            using AppDbContext context = _contextFactory.CreateDbContext();
            return await context.Services.FirstOrDefaultAsync(s => s.ServiceNumber == serviceNumber);
        }

    }
}
