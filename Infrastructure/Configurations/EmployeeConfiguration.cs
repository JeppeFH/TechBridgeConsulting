using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class EmployeeConfiguration : IEntityTypeConfiguration<EmployeeEntity>
{
    public void Configure(EntityTypeBuilder<EmployeeEntity> builder)
    {
        builder.ToTable("Employees");
        builder.HasKey(e => e.EmployeeId);

        /* Medarbejdernummer: fortløbende nummer, unikt */
        builder.Property(e => e.EmployeeNumber).
            HasDefaultValueSql("Næste værdi for Medarbejdernummer");

        builder.HasIndex(e => e.EmployeeNumber).IsUnique();

        /* Valueobjekter opstillet som kolonner i tabel */
        builder.ComplexProperty(e => e.Name, name =>
        {
            name.Property(n => n.FirstName).HasColumnName("FirstName").HasMaxLength(100).IsRequired();
            name.Property(n => n.LastName).HasColumnName("LastName").HasMaxLength(100).IsRequired();
        });

        builder.ComplexProperty(e => e.ContactInfo, contact =>
        {
            contact.Property(c => c.Email).HasColumnName("Email").HasMaxLength(200).IsRequired();
            contact.Property(c => c.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(20).IsRequired();
        });

        /* Gemt som tekst, så tabellen kan læses i database */
        builder.Property(e => e.ExperienceLevel).HasConversion<string>().HasMaxLength(20);

        /* Kompetencer som ligger på medarbejder, og kan blive slettet sammen */
        builder.HasMany(e => e.Competencies)
            .WithOne()
            .HasForeignKey(c => c.EmployeeId)
            .OnDelete(DeleteBehavior.Cascade);

        /* EF Core læser og skriver private _competencies list */
        builder.Navigation(e => e.Competencies).UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
