using Facade.DTO.Campaign;

namespace Facade.Queries.Campaign;

public interface IGetCampaignByIdQuery
{
    Task<ReadCampaignDto?> ExecuteAsync(Guid campaignId);
}
