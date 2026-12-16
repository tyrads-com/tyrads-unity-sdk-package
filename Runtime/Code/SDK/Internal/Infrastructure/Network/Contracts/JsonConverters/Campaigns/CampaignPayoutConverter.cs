using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CampaignPayoutConverter : JsonConverterBase<CampaignPayout>
    {
        public override CampaignPayout Deserialize(Dictionary<string, object> root)
        {
            return new CampaignPayout
            {
                totalPayoutConverted = root.GetDouble(nameof(CampaignPayout.totalPayoutConverted)),
                totalPlayablePayoutConverted = root.GetDouble(nameof(CampaignPayout.totalPlayablePayoutConverted)),
            };
        }
    }
}
