using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class AppDataConverter : JsonConverterBase<AppData>
    {
        public override AppData Deserialize(Dictionary<string, object> root)
        {
            return new AppData
            {
                id = root.GetInt(nameof(AppData.id)),
                title = root.GetString(nameof(AppData.title)),
                packageName = root.GetString(nameof(AppData.packageName)),
                rating = root.GetFloat(nameof(AppData.rating)),
                previewUrl = root.GetString(nameof(AppData.previewUrl)),
                shortDescription = root.GetString(nameof(AppData.shortDescription)),
                store = root.GetString(nameof(AppData.store)),
                storeCategory = root.GetString(nameof(AppData.storeCategory)),
                thumbnail = root.GetString(nameof(AppData.thumbnail)),
            };
        }
    }
}
