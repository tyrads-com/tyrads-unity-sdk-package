using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network
{
    internal interface IRequest
    {
        HttpMethodType GetRequestType();
        Dictionary<string, string> GetHeaders();
        string GetPopulatedPath();
        object GetBody();
    }
}
