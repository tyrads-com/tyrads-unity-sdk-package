using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class TranslationRequest : BaseRequest
    {
        private const string Uri = "translations/";

        private readonly string _languageCode;

        public TranslationRequest(string languageCode, Dictionary<string, string> headers) : base(headers)
        {
            _languageCode = languageCode;
        }

        public override HttpMethodType GetRequestType()
        {
            return HttpMethodType.Get;
        }

        public override string GetPopulatedPath()
        {
            return $"{Uri}{_languageCode}";
        }
    }
}
