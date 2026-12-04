using Facade.DTO.Campaign;

namespace Facade.Commands.Campaign;

public interface ICreateCampaignUseCase
{
    Task<Guid> ExecuteAsync(CreateCampaignDto dto);
}
