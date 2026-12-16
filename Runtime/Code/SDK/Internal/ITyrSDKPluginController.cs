using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure;

namespace TyrAds.Internal
{
    internal interface ITyrSDKPluginController : IService
    {
        event Action<OfferwallFailReason> OfferwallShowFailed;

        bool IsInitialized { get; }
        string UserId { get; }

        void SetCredential(InitConfig initConfig);
        Task<LoginResult> LoginUserAsync(LoginData loginData, CancellationToken cancellationToken = default);
        void OpenWebView(OffersRoutingData offersRoutingData = default);
        void SetLanguage(string languageCode);
        void SetPremiumWidgetStyle(PremiumWidgetVisualizationType visualStyle);
        void SetMediaSourceInfo(TyradsMediaSourceInfo info);
        void HandleApplicationFocus(bool hasFocus);
    }
}
