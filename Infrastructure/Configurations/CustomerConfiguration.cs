using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<CustomerEntity> 
{
    public void Configure(EntityTypeBuilder<CustomerEntity> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.CustomerId);

        builder.Property(c => c.CustomerNumber)
            .HasDefaultValueSql("NEXT VALUE FOR CustomerNumbers");

        builder.HasIndex(c => c.CustomerNumber).IsUnique();

        builder.Property(c => c.CompanyName).IsRequired().HasMaxLength(200);

        builder.Property(c => c.CvrNumber).IsRequired().HasMaxLength(8);
        builder.HasIndex(c => c.CvrNumber).IsUnique();

        builder.Property(c => c.FoundingDate).IsRequired();
        builder.Property(c => c.ContactPerson).IsRequired().HasMaxLength(100);

        builder.ComplexProperty(c => c.ContactInfo, contact =>
        {
            contact.Property(c => c.Email).HasColumnName("Email").HasMaxLength(200).IsRequired();
            contact.Property(c => c.PhoneNumber).HasColumnName("PhoneNumber").HasMaxLength(20).IsRequired();
        });

        builder.ComplexProperty(c => c.Address, address =>
        {
            address.Property(c => c.Street).HasColumnName("Street").HasMaxLength(200).IsRequired();
            address.Property(c => c.HouseNumber).HasColumnName("HouseNumber").HasMaxLength(10).IsRequired();
            address.Property(c => c.PostalCode).HasColumnName("PostalCode").HasMaxLength(20).IsRequired();
            address.Property(c => c.City).HasColumnName("City").HasMaxLength(100).IsRequired();
        });

        builder.Property(c => c.Notes).HasMaxLength(1000);
    }
}
