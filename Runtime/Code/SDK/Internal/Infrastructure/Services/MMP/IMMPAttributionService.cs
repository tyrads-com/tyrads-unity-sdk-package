using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.MMP
{
    internal interface IMMPAttributionService : IService
    {
        TyradsMediaSourceInfo ManualMediaSourceInfo { get; }

        void SetManualMediaSourceInfo(TyradsMediaSourceInfo info);

        Task<TyradsMediaSourceInfo> ResolveAsync(int timeoutMs, CancellationToken cancellationToken);
    }
}
