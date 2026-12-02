using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO.Campaign;


namespace Facade.Queries.Campaign;

public interface IGetAllCampaignQuery
{
    Task<List<ReadCampaignDTO>> ExecuteAsync();
}
