using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class CreativeData
    {
        public string creativeUrl;
        public CreativePack[] creativePacks;
    }
}
