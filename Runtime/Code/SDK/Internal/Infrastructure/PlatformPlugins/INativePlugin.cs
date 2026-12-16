using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;

namespace TyrAds.Internal.Infrastructure.PlatformPlugins
{
    internal interface INativePlugin : IService
    {
        event Action<UsageStatsRequestBody> PermitConsentUsageStatsGranted;

        Task<PlatformInitializationData> PerformPlatformInitializationAsync(CancellationToken cancellationToken);
        void PreloadWebView(string uri);
        void OpenWebView(string url);
        bool RequestPermission();
        void HandleApplicationInFocus();
    }
}
