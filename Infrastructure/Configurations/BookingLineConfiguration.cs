using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BookingLineConfiguration : IEntityTypeConfiguration<BookingLine>
{
    public void Configure(EntityTypeBuilder<BookingLine> builder)
    {
        builder.ToTable("BookingLines");
        builder.HasKey(e => e.BookingLineId);

        builder.Property(e => e.BookingLineNumber).
            HasDefaultValueSql("NEXT VALUE FOR BookingLineNumber");
        builder.HasIndex(e => e.BookingLineNumber).IsUnique();

        // builder.Property(e => e.Duration).HasPrecision(5, 2);      // det som Sandra allerede havde skrevet til dig
        // builder.Property(e => e.HourlyRate).HasPrecision(18, 2);   
        // builder.Ignore(e => e.LineAmount);                         

        builder.HasOne<ServiceEntity>().WithMany()
            .HasForeignKey(e => e.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<EmployeeEntity>().WithMany()
            .HasForeignKey(e => e.EmployeeId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.Property(e => e.Duration).HasPrecision(5, 2);
    }
}
