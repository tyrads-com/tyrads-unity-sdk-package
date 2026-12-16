using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network.Services.Connector
{
    internal interface IRestConnector : IDisposable
    {
        Task<RawResponseResult> SendMessageAsync(RestMessageProperties properties, CancellationToken cancellationToken);
    }
}
