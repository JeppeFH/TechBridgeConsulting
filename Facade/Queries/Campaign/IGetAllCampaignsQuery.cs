using Facade.DTO.Campaign;

namespace Facade.Queries.Campaign;

public interface IGetAllCampaignsQuery
{
    Task<List<ReadCampaignDto>> ExecuteAsync();
}
