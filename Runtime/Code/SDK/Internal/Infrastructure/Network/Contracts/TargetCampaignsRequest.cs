using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class TargetCampaignsRequest : BaseRequest
    {
        private const string Uri = "campaigns?lang={0}";

        private readonly string _language;

        public TargetCampaignsRequest(string language, Dictionary<string, string> headers) : base(headers)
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
