using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CampaignConverter : JsonConverterBase<Campaign>
    {
        public override Campaign Deserialize(Dictionary<string, object> root)
        {
            return new Campaign
            {
                campaignId = root.GetInt(nameof(Campaign.campaignId)),
                campaignName = root.GetString(nameof(Campaign.campaignName)),
                campaignDescription = root.GetString(nameof(Campaign.campaignDescription)),
                availableCurrencies = root.GetDictionary<Currency>(nameof(Campaign.availableCurrencies)),
                payoutSummary = root.GetDictionary<CampaignPayout>(nameof(Campaign.payoutSummary)),
                validity = root.Get<Validity>(nameof(Campaign.validity)),
                app = root.Get<AppData>(nameof(Campaign.app)),
                tracking = root.Get<TrackingData>(nameof(Campaign.tracking)),
                creative = root.Get<CreativeData>(nameof(Campaign.creative)),
            };
        }
    }
}
