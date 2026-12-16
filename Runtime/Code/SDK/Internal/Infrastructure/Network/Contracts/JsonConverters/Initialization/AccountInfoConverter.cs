using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Initialization
{
    internal sealed class AccountInfoConverter : JsonConverterBase<AccountInfo>
    {
        public override AccountInfo Deserialize(Dictionary<string, object> root)
        {
            return new AccountInfo
            {
                id = root.GetInt(nameof(AccountInfo.id)),
                publisherUserId = root.GetString(nameof(AccountInfo.publisherUserId)),
            };
        }
    }
}
