using System;
using System.Collections.Generic;
using System.Text;
using Domain;
using Domain.Enums;
using Infrastructure.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Infrastructure.Configurations;

public class CampaignServiceConfigurations : IEntityTypeConfiguration<CampaignService>
{
    public void Configure(EntityTypeBuilder<CampaignService> builder)
    {
        builder.HasKey(cs => new { cs.CampaignId, cs.ServiceId });
        builder.ToTable("CampaignServices");

        builder.HasOne<ServiceEntity>()
            .WithMany()
            .HasForeignKey(cs => cs.ServiceId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
