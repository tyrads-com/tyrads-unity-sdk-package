using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class ValidityConverter : JsonConverterBase<Validity>
    {
        public override Validity Deserialize(Dictionary<string, object> root)
        {
            return new Validity
            {
                isRetryDownload = root.GetBool(nameof(Validity.isRetryDownload)),
                isActivated = root.GetBool(nameof(Validity.isActivated)),
                isOldUser = root.GetBool(nameof(Validity.isOldUser)),
                isInstalled = root.GetBool(nameof(Validity.isInstalled)),
                capReached = root.GetBool(nameof(Validity.capReached)),
            };
        }
    }
}
