using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class InitializeRequest : BaseRequest
    {
        private const string Uri = "initialize";

        private readonly InitializeRequestBody _initializeRequestBody;

        public InitializeRequest(
            InitializeRequestBody initializeRequestBody,
            Dictionary<string, string> headers) : base(headers)
        {
            _initializeRequestBody = initializeRequestBody;
        }

        public override HttpMethodType GetRequestType()
        {
            return HttpMethodType.Post;
        }

        public override string GetPopulatedPath()
        {
            return Uri;
        }

        public override object GetBody()
        {
            return _initializeRequestBody.ToJson();
        }
    }
}
