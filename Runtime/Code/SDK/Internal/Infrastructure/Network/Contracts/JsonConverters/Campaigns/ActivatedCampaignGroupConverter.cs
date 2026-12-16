using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class ActivatedCampaignGroupConverter : JsonConverterBase<ActivatedCampaignGroup>
    {
        public override ActivatedCampaignGroup Deserialize(Dictionary<string, object> root)
        {
            return new ActivatedCampaignGroup
            {
                groupName = root.GetString(nameof(ActivatedCampaignGroup.groupName)),
                availableCurrencies = root.GetDictionary<Currency>(nameof(ActivatedCampaignGroup.availableCurrencies)),
                campaigns = root.GetArray<ActiveCampaign>(nameof(ActivatedCampaignGroup.campaigns)),
            };
        }
    }
}
