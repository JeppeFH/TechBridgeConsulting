using Domain;
using Facade.Commands.Campaign;
using Facade.DTO.Campaign;
using Infrastructure.Interfaces;

namespace UseCases.Commands.Campaign;

public class UpdateCampaignUseCase : IUpdateCampaignUseCase
{
    private readonly ICampaignRepository _campaignRepository;

    public UpdateCampaignUseCase(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task ExecuteAsync(UpdateCampaignDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        /* Henter Kampagne */
        CampaignEntity? campaign = await _campaignRepository.GetByIdAsync(dto.CampaignId);

        if (campaign == null)
        {
           throw new InvalidOperationException($"Kampagnen: {dto.CampaignId} findes ikke.");
        }

        campaign.EditCampaign(
            dto.Name,
            dto.Type,
            dto.StartDate,
            dto.EndDate,
            dto.DiscountPercentage,
            dto.ServiceIds
            );

        await _campaignRepository.UpdateAsync(campaign);
    }
}
