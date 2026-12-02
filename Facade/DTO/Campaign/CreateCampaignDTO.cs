using System;
using System.Collections.Generic;
using System.Text;
using Domain.Enums;
using Facade.DTO.Campaign;

namespace Facade.DTO.Campaign;

public class CreateCampaignDTO
{
    public Guid CampaignId { get; set; }
    public string Name { get; set; }
    public CampaignType Type { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal DiscountPercentage { get; set; }
    public List<Guid> ServiceIds { get; set; } = new List<Guid>();


}
