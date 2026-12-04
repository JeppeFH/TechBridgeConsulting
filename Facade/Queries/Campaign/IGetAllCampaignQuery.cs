using Facade.DTO.Campaign;

namespace Facade.Queries.Campaign;

public interface IGetAllCampaignQuery
{
    Task<List<ReadCampaignDto>> ExecuteAsync();
}
