using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class TrackingData
    {
        public string impressionUrl;
        public string clickUrl;
        // ReSharper disable once InconsistentNaming
        public string s2sClickUrl;
    }
}
