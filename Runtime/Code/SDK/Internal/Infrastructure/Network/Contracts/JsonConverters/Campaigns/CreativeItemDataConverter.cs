using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CreativeItemDataConverter : JsonConverterBase<CreativeItemData>
    {
        public override CreativeItemData Deserialize(Dictionary<string, object> root)
        {
            return new CreativeItemData
            {
                creativeId = root.GetInt(nameof(CreativeItemData.creativeId)),
                fileUrl = root.GetString(nameof(CreativeItemData.fileUrl)),
            };
        }
    }
}
