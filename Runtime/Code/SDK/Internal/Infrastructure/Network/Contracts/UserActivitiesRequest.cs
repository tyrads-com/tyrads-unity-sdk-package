using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class UserActivitiesRequest : BaseRequest
    {
        private const string Uri = "account/activity";

        private readonly TrackingEventRequestBody _trackingEventRequest;

        public UserActivitiesRequest(
            TrackingEventRequestBody trackingEventRequestBody,
            Dictionary<string, string> headers) : base(headers)
        {
            _trackingEventRequest = trackingEventRequestBody;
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
            return _trackingEventRequest;
        }
    }
}
