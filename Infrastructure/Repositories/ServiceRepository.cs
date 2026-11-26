using Domain;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ServiceRepository : IServiceRepository
{
    private readonly IDbContextFactory<AppDbContext> _contextFactory;

    public ServiceRepository(IDbContextFactory<AppDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    // Hent en ydelse via ID
    public async Task<ServiceEntity?> GetByIdAsync(Guid serviceId)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.ServiceId == serviceId);
    }

    // Hent alle ydelser
    public async Task<List<ServiceEntity>> GetAllAsync()
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        return await context.Services
            .AsNoTracking()
            .OrderBy(s => s.ServiceNumber)
            .ToListAsync();
    }

    // Tilføj ny ydelse
    public async Task AddAsync(ServiceEntity service)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        context.Services.Add(service);

        await context.SaveChangesAsync();
    }

    // Opdaterer ydelse
    public async Task UpdateAsync(ServiceEntity service)
    {
        using AppDbContext context = _contextFactory.CreateDbContext();

        ServiceEntity? existing = await context.Services
            .FirstOrDefaultAsync(s => s.ServiceId == service.ServiceId);

        if (existing is null)
        {
            throw new InvalidOperationException("Ydelsen findes ikke.");
        }

        existing.EditService(
            service.ServiceName,
            service.StandardHourlyRate,
            service.StandardDuration
            );

        await context.SaveChangesAsync();
    }
}
