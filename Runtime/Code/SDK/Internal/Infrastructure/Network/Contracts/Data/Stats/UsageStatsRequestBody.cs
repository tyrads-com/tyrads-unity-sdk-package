using System;
using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats
{
    [Serializable]
    internal class UsageStatsRequestBody
    {
        public List<UsageStats> usageStatsList;

        public int Count => usageStatsList.Count;

        public UsageStatsRequestBody(List<UsageStats> statsList)
        {
            usageStatsList = statsList;
        }
    }
}
