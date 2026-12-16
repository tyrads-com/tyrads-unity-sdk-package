using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class ActivatedCampaignsRequest : BaseRequest
    {
        private const string Uri = "campaigns/activated?lang={0}";

        private readonly string _language;

        public ActivatedCampaignsRequest(string language, Dictionary<string, string> headers) : base(headers)
        {
            _language = language;
        }

        public override HttpMethodType GetRequestType()
        {
            return HttpMethodType.Get;
        }

        public override string GetPopulatedPath()
        {
            return string.Format(Uri, _language);
        }
    }
}
