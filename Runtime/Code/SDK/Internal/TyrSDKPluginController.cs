using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.CampaignsRefresher;
using TyrAds.Internal.Infrastructure.Services.Initialization;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.MMP;
using TyrAds.Internal.Infrastructure.Services.OffersRouting;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal
{
    internal class TyrSDKPluginController : ITyrSDKPluginController
    {
        public event Action<OfferwallFailReason> OfferwallShowFailed;

        private readonly IStaticDataService _staticDataService;
        private readonly ISessionRegistrator _sessionProvider;
        private readonly INativePlugin _nativePlugin;
        private readonly ILocalizationProvider _localizationProvider;
        private readonly IInitializationService _initializationService;
        private readonly IOffersRoutingService _offersRoutingService;
        private readonly ICampaignsRefresherService _campaignsRefresherService;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IMMPAttributionService _mmpAttributionService;

        public bool IsInitialized => _sessionProvider.IsInitialized;
        public string UserId => _staticDataService.UserId;

        public TyrSDKPluginController(
            IStaticDataService staticDataService,
            ISessionRegistrator sessionProvider,
            INativePlugin nativePlugin,
            ILocalizationProvider localizationProvider,
            IInitializationService initializationService,
            IOffersRoutingService offersRoutingService,
            ICampaignsRefresherService campaignsRefresherService,
            IPushNotificationService pushNotificationService,
            IMMPAttributionService mmpAttributionService)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;
            _nativePlugin = nativePlugin;
            _localizationProvider = localizationProvider;
            _initializationService = initializationService;
            _offersRoutingService = offersRoutingService;
            _campaignsRefresherService = campaignsRefresherService;
            _pushNotificationService = pushNotificationService;
            _mmpAttributionService = mmpAttributionService;

            _offersRoutingService.OfferwallShowFailed += OnOfferwallShowFailed;
        }

        public void Dispose()
        {
            _offersRoutingService.OfferwallShowFailed -= OnOfferwallShowFailed;
        }

        public void SetCredential(InitConfig initConfig)
        {
            if (initConfig == null)
            {
                return;
            }

            _sessionProvider.RegisterSessionConfig(initConfig.SessionConfig);
            _staticDataService.ScreenOrientationPref = initConfig.ScreenOrientationPreference;
        }

        public Task<LoginResult> LoginUserAsync(LoginData loginData, CancellationToken cancellationToken = default)
        {
            return _initializationService.InitializeAsync(loginData, cancellationToken);
        }

        public void HandleApplicationFocus(bool hasFocus)
        {
            if (!hasFocus)
            {
                return;
            }

            _nativePlugin.HandleApplicationInFocus();
            _campaignsRefresherService.Refresh();

            if (_sessionProvider.IsInitialized)
            {
                _pushNotificationService.CheckPendingDeepLink(_offersRoutingService);
            }
        }

        public void OpenWebView(OffersRoutingData offersRoutingData = default)
        {
            _offersRoutingService.OpenOffers(offersRoutingData);
        }

        public void SetLanguage(string languageCode)
        {
            _localizationProvider.SetLanguage(languageCode);
        }

        public void SetPremiumWidgetStyle(PremiumWidgetVisualizationType visualStyle)
        {
            _staticDataService.PremiumWidgetVisualizationType = visualStyle;
        }

        public void SetMediaSourceInfo(TyradsMediaSourceInfo info)
        {
            _mmpAttributionService.SetManualMediaSourceInfo(info);
        }

        private void OnOfferwallShowFailed(OfferwallFailReason reason)
        {
            OfferwallShowFailed.TryToCall(reason);
        }
    }
}
