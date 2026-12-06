using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(e => e.BookingId);

        builder.Property(e => e.BookingNumber).
            HasDefaultValueSql("NEXT VALUE FOR BookingNumber");
        builder.HasIndex(e => e.BookingNumber).IsUnique();

        builder.HasOne<CustomerEntity>().WithMany()
            .HasForeignKey(e => e.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(e => e.BookingLines).WithOne()
            .HasForeignKey(e => e.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(e => e.ProductLines).WithOne()
            .HasForeignKey(e => e.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        //builder.Ignore(e => e.ServiceSum);
        // builder.Ignore(e => e.TravelFee);
    }
}
