using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats
{
    [Serializable]
    internal class UsageStats
    {
        public string packageName;
        public long firstTimeStamp;
        public long lastTimeStamp;
        public long lastTimeUsed;
        public long foregroundTime;

        public override string ToString()
        {
            return
                $"Package: {packageName}; Time in foreground: {foregroundTime}; First Time Stamp: {firstTimeStamp}; Last Time Used: {lastTimeUsed};";
        }
    }
}
