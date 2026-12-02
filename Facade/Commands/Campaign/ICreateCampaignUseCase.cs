using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO.Campaign;

namespace Facade.Commands.CampaignCommands;

public interface ICreateCampaignUseCase
{
    Task<Guid> ExecuteAsync(CreateCampaignDTO createCampaignDTO);
}
