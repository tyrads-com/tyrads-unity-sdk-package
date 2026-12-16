using System;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

// ReSharper disable InconsistentNaming
namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class Campaign
    {
        public int campaignId;
        public string campaignName;
        public string campaignDescription;
        public Validity validity;
        public AppData app;
        public TrackingData tracking;
        public CreativeData creative;
        public Dictionary<string, Currency> availableCurrencies;
        public Dictionary<string, CampaignPayout> payoutSummary;
    }
}
