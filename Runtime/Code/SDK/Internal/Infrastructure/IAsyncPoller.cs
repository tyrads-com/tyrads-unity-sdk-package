using System;
using System.Threading;
using System.Threading.Tasks;

namespace TyrAds.Internal.Infrastructure
{
    internal interface IAsyncPoller
    {
        Task<bool> PollUntilAsync(
            Func<Task<bool>> condition,
            TimeSpan timeout,
            TimeSpan interval,
            CancellationToken cancellationToken);
    }
}
