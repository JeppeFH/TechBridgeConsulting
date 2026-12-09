using Domain;
using Facade.DTO.Campaign;

namespace UseCases.Mapping;

internal static class CampaignMapper
{
    public static ReadCampaignDto ToDto(CampaignEntity campaign)
    {
        return new ReadCampaignDto
        {
            CampaignId = campaign.CampaignId,
            Name = campaign.Name,
            Type = campaign.Type,
            StartDate = campaign.StartDate,
            EndDate = campaign.EndDate,
            DiscountPercentage = campaign.DiscountPercentage,
            ServiceIds = campaign.Services.Select(s => s.ServiceId).ToList()
        };
    }
}
