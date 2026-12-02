using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO.Campaign;

namespace Facade.Commands.CampaignCommands;

public interface IUpdateCampaignUseCase
{
    Task ExecuteAsync(UpdateCampaignDTO updateCampaignDTO);
}
