using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CreativeDataConverter : JsonConverterBase<CreativeData>
    {
        public override CreativeData Deserialize(Dictionary<string, object> root)
        {
            return new CreativeData
            {
                creativeUrl = root.GetString(nameof(CreativeData.creativeUrl)),
                creativePacks = root.GetArray<CreativePack>(nameof(CreativeData.creativePacks)),
            };
        }
    }
}
