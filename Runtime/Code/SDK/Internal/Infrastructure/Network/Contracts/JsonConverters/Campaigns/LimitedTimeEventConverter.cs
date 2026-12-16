using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class LimitedTimeEventConverter : JsonConverterBase<LimitedTimeEvent>
    {
        public override LimitedTimeEvent Deserialize(Dictionary<string, object> root)
        {
            return new LimitedTimeEvent
            {
                id = root.GetInt(nameof(LimitedTimeEvent.id)),
                payoutInfo = root.GetDictionary<PayoutInfo>(nameof(LimitedTimeEvent.payoutInfo)),
                limitedTimeEventRemainingSeconds =
                    root.GetInt(nameof(LimitedTimeEvent.limitedTimeEventRemainingSeconds)),
                dailyCount = root.GetInt(nameof(LimitedTimeEvent.dailyCount)),
                dailyLimit = root.GetInt(nameof(LimitedTimeEvent.dailyLimit)),
                conversionStatus = root.GetString(nameof(LimitedTimeEvent.conversionStatus)),
                eventName = root.GetString(nameof(LimitedTimeEvent.eventName)),
                allowDuplicateEvents = root.GetBool(nameof(LimitedTimeEvent.allowDuplicateEvents)),
                isLimitedTimeEvent = root.GetBool(nameof(LimitedTimeEvent.isLimitedTimeEvent)),
            };
        }
    }
}
