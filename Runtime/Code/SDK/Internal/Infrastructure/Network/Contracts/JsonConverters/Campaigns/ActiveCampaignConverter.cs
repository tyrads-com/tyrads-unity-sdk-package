using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class ActiveCampaignConverter : JsonConverterBase<ActiveCampaign>
    {
        public override ActiveCampaign Deserialize(Dictionary<string, object> root)
        {
            return new ActiveCampaign
            {
                campaignId = root.GetInt(nameof(ActiveCampaign.campaignId)),
                campaignName = root.GetString(nameof(ActiveCampaign.campaignName)),
                campaignDescription = root.GetString(nameof(ActiveCampaign.campaignDescription)),
                availableCurrencies = root.GetDictionary<Currency>(nameof(ActiveCampaign.availableCurrencies)),
                validity = root.Get<Validity>(nameof(ActiveCampaign.validity)),
                app = root.Get<AppData>(nameof(ActiveCampaign.app)),
                limitedTimeEvents = root.GetArray<LimitedTimeEvent>(nameof(ActiveCampaign.limitedTimeEvents)),
            };
        }
    }
}
