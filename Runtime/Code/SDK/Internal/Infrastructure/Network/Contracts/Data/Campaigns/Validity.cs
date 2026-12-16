using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class Validity
    {
        public bool isRetryDownload;
        public bool isActivated;
        public bool isOldUser;
        public bool isInstalled;
        public bool capReached;
    }
}
