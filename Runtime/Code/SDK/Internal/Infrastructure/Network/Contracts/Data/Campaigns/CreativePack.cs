using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class CreativePack
    {
        public int creativePackId;
        public CreativeItemData[] creatives;
    }
}
