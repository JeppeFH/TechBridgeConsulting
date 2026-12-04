namespace Domain;

/* Ydelse som kampagnen gælder for. Child-entitet i CampaignEntity */
public class CampaignService
{
    public Guid CampaignId { get; private set; }
    public Guid ServiceId { get; private set; }

    private CampaignService() { }

    internal CampaignService(Guid campaignId, Guid serviceId)
    {
        CampaignId = campaignId;
        ServiceId = serviceId;
    }

}
