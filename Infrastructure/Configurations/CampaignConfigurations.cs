using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Domain.Enums;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Configurations;

public class CampaignConfigurations : IEntityTypeConfiguration<CampaignEntity>
{
    public void Configure(EntityTypeBuilder<CampaignEntity> builder)
    {
        builder.HasKey(c => c.CampaignId);
        builder.Property(c => c.Name).IsRequired().HasMaxLength(100);
        builder.Property(c => c.Type).IsRequired();
        builder.Property(c => c.StartDate).IsRequired();
        builder.Property(c => c.EndDate).IsRequired();
        builder.Property(c => c.DiscountPercentage).IsRequired().HasColumnType("decimal(5, 2)");

        // Configure the many-to-many relationship with CampaignServiceEntity
        builder.HasMany(c => c.Services)
               .WithOne()
               .HasForeignKey(cs => cs.CampaignId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(c => c.Services)
               .UsePropertyAccessMode(PropertyAccessMode.Field);
    }
}
