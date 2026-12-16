using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Initialization
{
    internal sealed class AppInfoConverter : JsonConverterBase<AppInfo>
    {
        public override AppInfo Deserialize(Dictionary<string, object> root)
        {
            return new AppInfo
            {
                headerColor = root.GetString(nameof(AppInfo.headerColor)),
                premiumColor = root.GetString(nameof(AppInfo.premiumColor)),
                mainColor = root.GetString(nameof(AppInfo.mainColor)),
            };
        }
    }
}
