using System;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

// ReSharper disable InconsistentNaming
namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class ActiveCampaign
    {
        public int campaignId;
        public string campaignName;
        public string campaignDescription;
        public Validity validity;
        public AppData app;
        public LimitedTimeEvent[] limitedTimeEvents;
        public Dictionary<string, Currency> availableCurrencies;
    }
}
