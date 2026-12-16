using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class ActivateCampaignRequest : BaseRequest
    {
        private const string Uri = "campaigns/{0}/activate";

        private readonly string _campaignId;

        public ActivateCampaignRequest(string campaignId, Dictionary<string, string> headers) : base(headers)
        {
            _campaignId = campaignId;
        }

        public override HttpMethodType GetRequestType()
        {
            return HttpMethodType.Post;
        }

        public override string GetPopulatedPath()
        {
            return string.Format(Uri, _campaignId);
        }

        public override object GetBody()
        {
            return new ActivateCampaign
            {
                currencyId = null,
                placementId = null,
            };
        }
    }
}
