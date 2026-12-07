using Domain;
using Facade.DTO.Campaign;
using Facade.Queries.Campaign;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Campaign;

public class GetAllCampaignsQuery : IGetAllCampaignsQuery
{
    private readonly ICampaignRepository _campaignRepository;

    public GetAllCampaignsQuery(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task<List<ReadCampaignDto>> ExecuteAsync()
    {
        List<CampaignEntity> campaigns = await _campaignRepository.GetAllAsync();

        return campaigns.Select(CampaignMapper.ToDto).ToList();
    }

}
