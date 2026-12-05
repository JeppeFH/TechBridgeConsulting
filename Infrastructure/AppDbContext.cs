using Domain;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure;

public class AppDbContext : DbContext
{
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();
    public DbSet<ServiceEntity> Services => Set<ServiceEntity>();
    public DbSet<BookingEntity> Bookings => Set<BookingEntity>();
    public DbSet<CustomerEntity> Customers => Set<CustomerEntity>();
    public DbSet<ProductEntity> Products => Set<ProductEntity>();
    public DbSet<CampaignEntity> Campaigns => Set<CampaignEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasSequence<int>("EmployeeNumbers").StartsAt(1001).IncrementsBy(1);
        modelBuilder.HasSequence<int>("ServiceNumbers").StartsAt(1).IncrementsBy(1);
        modelBuilder.HasSequence<int>("ProductNumbers").StartsAt(1).IncrementsBy(1);
        modelBuilder.HasSequence<int>("CustomerNumbers").StartsAt(1001).IncrementsBy(1);
        modelBuilder.HasSequence<int>("BookingNumber").StartsAt(1001).IncrementsBy(1);
        modelBuilder.HasSequence<int>("BookingLineNumber").StartsAt(1001).IncrementsBy(1);

        /* Finder alle IEntityTypeConfiguration-klasser i Infrastructure */
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
