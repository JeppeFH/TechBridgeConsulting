using Microsoft.EntityFrameworkCore;
using Domain;
using Infrastructure.Interfaces;

namespace Infrastructure.Repositories;

public class CampaignRepository : ICampaignRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public CampaignRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<CampaignEntity?> GetByIdAsync(Guid campaignId)
    {
        using AppDbContext context = _dbContextFactory.CreateDbContext();
        return await context.Campaigns
            .Include(c => c.Services)
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.CampaignId == campaignId);
    }

    public async Task<List<CampaignEntity>> GetAllAsync()
    {
        using AppDbContext context = _dbContextFactory.CreateDbContext();
        return await context.Campaigns
            .Include(c => c.Services)
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task AddAsync(CampaignEntity campaign)
    {
        using AppDbContext context = _dbContextFactory.CreateDbContext();
        context.Campaigns.Add(campaign);
        await context.SaveChangesAsync();
    }

    public async Task UpdateAsync(CampaignEntity campaign)
    {
        using AppDbContext context = _dbContextFactory.CreateDbContext();
        CampaignEntity? existing = await context.Campaigns
            .Include(c => c.Services)
            .FirstOrDefaultAsync(c => c.CampaignId == campaign.CampaignId);

        if (existing is null)
        {
            throw new InvalidOperationException("Kampagnen findes ikke.");
        }

        existing.EditCampaign(campaign.Name, campaign.Type, campaign.StartDate, campaign.EndDate, campaign.DiscountPercentage, new List<Guid>(campaign.Services.Select(s => s.ServiceId)));

        await context.SaveChangesAsync();
    }
}
