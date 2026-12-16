using System.Collections.Generic;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider
{
    internal interface IApiHeadersProvider : IService
    {
        Dictionary<string, string> GetDefaultApiHeaders(SessionConfig sessionConfig);
        Dictionary<string, string> GetInitialApiHeaders(SessionConfig sessionConfig);
        Dictionary<string, string> GetCommonApiHeaders();
    }
}
