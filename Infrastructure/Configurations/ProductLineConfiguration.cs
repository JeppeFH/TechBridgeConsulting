using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class ProductLineConfiguration : IEntityTypeConfiguration<ProductLine>
{
    public void Configure(EntityTypeBuilder<ProductLine> builder)
    {
        builder.ToTable("ProductLines");
        builder.HasKey(pl => pl.ProductLineId);

        builder.Property(pl => pl.Quantity).IsRequired();

        builder.Property(pl => pl.ProductPrice).IsRequired().HasPrecision(18, 2);

        builder.Ignore(pl => pl.TotalPrice);

        builder.HasOne<ProductEntity>()
            .WithMany()
            .HasForeignKey(pl => pl.ProductId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
