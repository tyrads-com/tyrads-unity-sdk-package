using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class TranslationsVersionRequest : BaseRequest
    {
        private const string Uri = "translations/version";

        private readonly InitializeRequestBody _initializeRequestBody;

        public TranslationsVersionRequest(Dictionary<string, string> headers) : base(headers)
        {
        }

        public override HttpMethodType GetRequestType()
        {
            return HttpMethodType.Get;
        }

        public override string GetPopulatedPath()
        {
            return Uri;
        }
    }
}
