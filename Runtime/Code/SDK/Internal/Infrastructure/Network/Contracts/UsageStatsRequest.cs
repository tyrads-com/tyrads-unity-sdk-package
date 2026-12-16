using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    internal class UsageStatsRequest : BaseRequest
    {
        private const string Uri = "usage-stats";

        private readonly UsageStatsRequestBody _usageStatsList;

        public UsageStatsRequest(UsageStatsRequestBody usageStatsList, Dictionary<string, string> headers) : base(
            headers)
        {
            _usageStatsList = usageStatsList;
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
            return _usageStatsList;
        }
    }
}
