using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CreativePackConverter : JsonConverterBase<CreativePack>
    {
        public override CreativePack Deserialize(Dictionary<string, object> root)
        {
            return new CreativePack
            {
                creativePackId = root.GetInt(nameof(CreativePack.creativePackId)),
                creatives = root.GetArray<CreativeItemData>(nameof(CreativePack.creatives)),
            };
        }
    }
}
