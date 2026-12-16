using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Initialization
{
    internal sealed class InitializeDataConverter : JsonConverterBase<InitializeData>
    {
        public override InitializeData Deserialize(Dictionary<string, object> root)
        {
            return new InitializeData
            {
                appInfo = root.Get<AppInfo>(nameof(InitializeData.appInfo)),
                accountInfo = root.Get<AccountInfo>(nameof(InitializeData.accountInfo)),
                newRegisteredUser = root.GetBool(nameof(InitializeData.newRegisteredUser)),
                newRegisteredDevice = root.GetBool(nameof(InitializeData.newRegisteredDevice)),
                token = root.GetString(nameof(InitializeData.token)),
                accessStatus = root.GetString(nameof(InitializeData.accessStatus)),
                messageKey = root.GetString(nameof(InitializeData.messageKey)),
            };
        }
    }
}
