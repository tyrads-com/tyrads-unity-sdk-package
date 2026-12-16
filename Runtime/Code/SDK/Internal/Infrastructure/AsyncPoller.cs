using System;
using System.Threading;
using System.Threading.Tasks;

namespace TyrAds.Internal.Infrastructure
{
    internal sealed class AsyncPoller : IAsyncPoller
    {
        public async Task<bool> PollUntilAsync(
            Func<Task<bool>> condition,
            TimeSpan timeout,
            TimeSpan interval,
            CancellationToken cancellationToken)
        {
            DateTime deadline = DateTime.UtcNow + timeout;

            while (DateTime.UtcNow < deadline)
            {
                cancellationToken.ThrowIfCancellationRequested();

                if (await condition())
                {
                    return true;
                }

                await Task.Delay(interval, cancellationToken);
            }

            return false;
        }
    }
}
