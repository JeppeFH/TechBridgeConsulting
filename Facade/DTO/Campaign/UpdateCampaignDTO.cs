using System;
using System.Collections.Generic;
using System.Text;
using Facade.DTO.Campaign;
using Domain.Enums;
using Domain;

namespace Facade.DTO.Campaign;

public class UpdateCampaignDTO
{
    public Guid CampaignId { get; set; }
    public string Name { get; set; }
    public CampaignType Type { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public decimal DiscountPercentage { get; set; }
    public List<Guid> ServiceIds { get; set; } = new List<Guid>();
    
}
