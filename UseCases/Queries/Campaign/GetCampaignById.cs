using Domain;
using Facade.DTO.Campaign;
using Facade.Queries.Campaign;
using Infrastructure.Interfaces;
using UseCases.Mapping;

namespace UseCases.Queries.Campaign;

public class GetCampaignById : IGetCampaignByIdQuery
{
    private readonly ICampaignRepository _campaignRepository;

    public GetCampaignById(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task<ReadCampaignDto?> ExecuteAsync(Guid campaignId)
    {
        CampaignEntity? campaign = await _campaignRepository.GetByIdAsync(campaignId);

        if (campaign is null)
        {
            return null;
        }

        return CampaignMapper.ToDto(campaign);
    }

}
