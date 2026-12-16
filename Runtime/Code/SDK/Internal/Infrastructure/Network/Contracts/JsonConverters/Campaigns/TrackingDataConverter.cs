using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class TrackingDataConverter : JsonConverterBase<TrackingData>
    {
        public override TrackingData Deserialize(Dictionary<string, object> root)
        {
            return new TrackingData
            {
                impressionUrl = root.GetString(nameof(TrackingData.impressionUrl)),
                clickUrl = root.GetString(nameof(TrackingData.clickUrl)),
                s2sClickUrl = root.GetString(nameof(TrackingData.s2sClickUrl)),
            };
        }
    }
}
