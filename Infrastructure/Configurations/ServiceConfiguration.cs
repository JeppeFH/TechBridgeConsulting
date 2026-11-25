using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

/* Note til Sandra: Jeg har tilføjet lidt til denne så den fungerer
 * til kompetencer for medarbejder, men ved ikke om du har flere properties
 som skal tilføjes (du kan bare slette denne besked når du comitter dit)*/
public class ServiceConfiguration : IEntityTypeConfiguration<ServiceEntity>
{
    public void Configure(EntityTypeBuilder<ServiceEntity> builder)
    {
        builder.ToTable("Services");
        builder.HasKey(s => s.ServiceId);

        /* Ydelsesnummer: fortløbende nummer, unikt */
        builder.Property(e => e.ServiceNumber).
            HasDefaultValueSql("NEXT VALUE FOR ServiceNumbers");

        builder.HasIndex(e => e.ServiceNumber).IsUnique();

        builder.Property(s => s.ServiceName).HasMaxLength(100).IsRequired();
        builder.Property(s => s.StandardHourlyRate).HasPrecision(18, 2);
        builder.Property(s => s.StandardDuration).HasPrecision(5, 2);
    }
}
