using Facade.DTO.Campaign;

namespace Facade.Commands.Campaign;

public interface IUpdateCampaignUseCase
{
    Task ExecuteAsync(UpdateCampaignDto dto);
}
