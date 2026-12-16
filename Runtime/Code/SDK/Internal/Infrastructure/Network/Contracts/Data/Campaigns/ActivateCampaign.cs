using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class ActivateCampaign
    {
        public string placementId;
        public string currencyId;
    }
}
