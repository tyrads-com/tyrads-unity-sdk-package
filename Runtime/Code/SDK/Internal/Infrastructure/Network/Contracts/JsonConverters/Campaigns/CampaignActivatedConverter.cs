using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class CampaignActivatedConverter : JsonConverterBase<CampaignActivated>
    {
        public override CampaignActivated Deserialize(Dictionary<string, object> root)
        {
            return new CampaignActivated
            {
                isCampaignActivated = root.GetBool(nameof(CampaignActivated.isCampaignActivated)),
            };
        }
    }
}
