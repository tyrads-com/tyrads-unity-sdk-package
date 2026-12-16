using System;
using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class LimitedTimeEvent
    {
        public int id;
        public int limitedTimeEventRemainingSeconds;
        public int dailyCount;
        public int dailyLimit;
        public string conversionStatus;
        public string eventName;
        public bool isLimitedTimeEvent;
        public bool allowDuplicateEvents;
        // ReSharper disable once InconsistentNaming
        public Dictionary<string, PayoutInfo> payoutInfo;
    }
}
