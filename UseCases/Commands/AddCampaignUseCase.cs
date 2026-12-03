using System;
using System.Collections.Generic;
using System.Text;
using Infrastructure.Repositories;
using Facade;
using Facade.Commands.Campaign;
using Facade.DTO.Campaign;
using Facade.Commands;
using Infrastructure.Interfaces;
using Domain; 


namespace UseCases.Commands;

public class AddCampaignUseCase : ICreateCampaignUseCase
{
  
        private readonly ICampaignRepository _campaignRepository;

    public AddCampaignUseCase(ICampaignRepository campaignRepository)
    {
        _campaignRepository = campaignRepository;
    }

    public async Task<Guid> ExecuteAsync(CreateCampaignDTO createCampaignDTO)
    {
        ArgumentNullException.ThrowIfNull(createCampaignDTO);
        CampaignEntity campaign = new CampaignEntity(
            Guid.NewGuid(),
            createCampaignDTO.Name,
            createCampaignDTO.Type,
            createCampaignDTO.StartDate,
            createCampaignDTO.EndDate,
            createCampaignDTO.DiscountPercentage,
            createCampaignDTO.ServiceIds);


        await _campaignRepository.AddAsync(campaign);
        return campaign.CampaignId;
    }
}
