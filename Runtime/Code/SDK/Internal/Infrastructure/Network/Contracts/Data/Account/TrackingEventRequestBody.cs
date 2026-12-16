using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account
{
    [Serializable]
    internal class TrackingEventRequestBody
    {
        public string activity;
        public int campaignId;
        public PremiumUserActivityInfo[] premiumCampaignItems;
    }
}
