namespace TyrAds.Internal.Infrastructure.Services.Tracking
{
    internal interface ITrackingService : IService
    {
        void SendTrackingEvent(string activity);
        void SendCampaignActivatedTrackingEvent(string eventName, int campaignId);
        void SendPremiumCampaignShownTrackingEvent(int[] campaignsId);
    }
}
