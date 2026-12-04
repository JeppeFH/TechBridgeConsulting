using Domain;

namespace Infrastructure.Interfaces;

public interface ICampaignRepository
{
    Task<CampaignEntity?> GetByIdAsync(Guid campaignId);
    Task<List<CampaignEntity>> GetAllAsync();
    Task AddAsync(CampaignEntity campaign);
    Task UpdateAsync(CampaignEntity campaign);
}
