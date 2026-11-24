using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class EmployeeCompetencyConfiguration : IEntityTypeConfiguration<EmployeeCompetency>
{
    public void Configure(EntityTypeBuilder<EmployeeCompetency> builder)
    {
        builder.ToTable("EmployeeCompetencies");

        /* Composit key: Den samme ydelse kan registreres én gang pr. medarbejder. */
        builder.HasKey(c => new { c.EmployeeId, c.ServiceId });

        /* FK til ydelseentitet */   
        // Restrict betyder at én ydelse ikke kan blive slettet imens en medarbejder har det som kompetence. (modsat Cascade) 
        builder.HasOne<ServiceEntity>()
            .WithMany()
            .HasForeignKey(c => c.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
