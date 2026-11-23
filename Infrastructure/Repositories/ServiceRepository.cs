using System;
using System.Collections.Generic;
using System.Text;
using Infrastructure.Interfaces2;
using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories
{
    public class ServiceRepository : IServiceRepository
    {
        //værktøjet: EF Cores DbContext injiceres via konstruktøren
        private readonly  AppDbContext _dbContext;

        public ServiceRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        // 2. Hent en entitet via ID
        public async Task<ServiceEntity2?> GetByIdAsync(Guid id)
        {
            return await _dbContext.Services.FindAsync(id);
        }

        // 3. Tilføj ny entitet
        public async Task AddAsync(ServiceEntity2 service)
        {
            await _dbContext.Services.AddAsync(service);
        }

        // 4. Gem ændringer i databasen
        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }

        public async Task<ServiceEntity2?> GetByServiceNumberAsync(int serviceNumber)
        {
            return await _dbContext.Services.FirstOrDefaultAsync(s => s.ServiceNumber == serviceNumber);
        }

    }
}
