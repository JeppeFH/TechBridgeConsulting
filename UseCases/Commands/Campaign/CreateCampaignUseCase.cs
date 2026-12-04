using Domain;
using Infrastructure.Interfaces;
using Facade.Commands.Campaign;
using Facade.DTO.Campaign;

namespace UseCases.Commands.Campaign;

public class CreateCampaignUseCase : ICreateCampaignUseCase
{
    private readonly ICampaignRepository _campaignRepository;

    public CreateCampaignUseCase(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateCampaignDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);

        CampaignEntity campaign = new CampaignEntity(
            dto.Name,
            dto.Type,
            dto.StartDate,
            dto.EndDate,
            dto.DiscountPercentage,
            dto.ServiceIds);

        await _campaignRepository.AddAsync(campaign);

        return campaign.CampaignId;
    }
}
