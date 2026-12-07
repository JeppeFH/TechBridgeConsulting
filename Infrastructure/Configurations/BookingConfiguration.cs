using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class BookingConfiguration : IEntityTypeConfiguration<BookingEntity>
{
    public void Configure(EntityTypeBuilder<BookingEntity> builder)
    {
        builder.ToTable("Bookings");
        builder.HasKey(b => b.BookingId);

        builder.Property(b => b.BookingNumber).
            HasDefaultValueSql("NEXT VALUE FOR BookingNumber");
        builder.HasIndex(b => b.BookingNumber).IsUnique();

        builder.HasOne<CustomerEntity>().WithMany()
            .HasForeignKey(b => b.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasMany(b => b.BookingLines).WithOne()
            .HasForeignKey(b => b.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasMany(b => b.ProductLines).WithOne()
            .HasForeignKey(b => b.BookingId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(b => b.DiscountDescription).HasMaxLength(200);
        builder.Property(b => b.DiscountAmount).HasPrecision(18, 2);

        builder.Ignore(b => b.ServiceSum);
        builder.Ignore(b => b.TravelFee);
        builder.Ignore(b => b.ProductSum);
        builder.Ignore(b => b.TotalSum);

    }
}
