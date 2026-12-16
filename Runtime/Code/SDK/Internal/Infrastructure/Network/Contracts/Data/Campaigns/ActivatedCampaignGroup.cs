using System;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

// ReSharper disable InconsistentNaming
namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class ActivatedCampaignGroup
    {
        public string groupName;
        public ActiveCampaign[] campaigns;
        public Dictionary<string, Currency> availableCurrencies;
    }
}
