using TyrAds.Internal.Infrastructure.Encryptor;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.CampaignsRefresher;
using TyrAds.Internal.Infrastructure.Services.Engagement;
using TyrAds.Internal.Infrastructure.Services.Factories;
using TyrAds.Internal.Infrastructure.Services.ImageProviders;
using TyrAds.Internal.Infrastructure.Services.Initialization;
using TyrAds.Internal.Infrastructure.Services.InitializationWizard;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.MMP;
using TyrAds.Internal.Infrastructure.Services.NativePluginFactory;
using TyrAds.Internal.Infrastructure.Services.OffersRouting;
using TyrAds.Internal.Infrastructure.Services.OrientationObserver;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Infrastructure.Services.TargetCampaigns;
using TyrAds.Internal.Infrastructure.Services.Timer;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Initializer
{
    internal class Bootstrapper
    {
        private const string SessionConfigVersion = "3.0";

        private ServicesResetManager _resetManager;
        private SessionProvider _sessionProvider;
        private StaticDataService _staticDataService;
        private ApiHeadersProvider _apiHeadersProvider;
        private EnvironmentService _environmentService;
        private OrientationService _orientationService;
        private IPushNotificationService _pushNotificationService;
        private INativePlugin _nativePlugin;
        private LocalizationProvider _localizationProvider;
        private TrackingService _trackingService;
        private CampaignsProvider _campaignsProvider;
        private EngagementProvider _engagementProvider;
        private CampaignsRefresherService _campaignsRefresherService;
        private CampaignActivationService _campaignActivationService;
        private MMPAttributionService _mmpAttributionService;

        public static bool IsInitialized { get; private set; }

        private ServicesLocator Services => ServicesLocator.Container;

        public static void Reset()
        {
            IsInitialized = false;
            ServicesLocator.Container.DisposeAll();
        }

        public void RegisterServices()
        {
            IsInitialized = true;
            Awaiter.Initialize();
            JsonConvertersRegistrator.RegisterConverters();

            RegisterDataServices();
            RegisterNetworkInfrastructure();
            RegisterPlatformPlugin();
            RegisterDomainServices();
            RegisterUIAndController();
        }

        private void RegisterDataServices()
        {
            _resetManager = new ServicesResetManager();
            Services.RegisterSingle<IServicesResetManager>(_resetManager);

            _sessionProvider = new SessionProvider();
            _resetManager.RegisterService(_sessionProvider);
            Services.RegisterSingle<ISessionProvider>(_sessionProvider);

            string configFileName = string.Format(AssetsPath.TyrSDKSessionFileNameTemplate, SessionConfigVersion);
            _staticDataService = new StaticDataService(_sessionProvider, configFileName);
            Services.RegisterSingle<IStaticDataService>(_staticDataService);
            _resetManager.RegisterService(_staticDataService);
            _staticDataService.LoadAll();
        }

        private void RegisterNetworkInfrastructure()
        {
            IPayloadEncryptorProvider payloadEncryptorProvider = new PayloadEncryptorProvider(_sessionProvider);

            _apiHeadersProvider = new ApiHeadersProvider(_staticDataService, _sessionProvider);
            Services.RegisterSingle<IApiHeadersProvider>(_apiHeadersProvider);

            _environmentService = new EnvironmentService(payloadEncryptorProvider, EnvironmentConfig.DefaultConfig);
            Services.RegisterSingle<IEnvironmentService>(_environmentService);

            ImageProvider imageProvider = new();
            Services.RegisterSingle<IImageProvider>(imageProvider);

            _orientationService = new OrientationService();
            Services.RegisterSingle<IOrientationService>(_orientationService);
        }

        private void RegisterPlatformPlugin()
        {
            // Push notification feature is disabled temporarily
            _pushNotificationService = new NoNotificationService();
            _pushNotificationService.Initialize();
            _nativePlugin = NativePluginFactory.CreatePlugin(_staticDataService, _pushNotificationService);
            Services.RegisterSingle(_nativePlugin);
        }

        private void RegisterDomainServices()
        {
            TranslationsCacheProvider translationsCacheProvider = new();

            TranslationsUpdateService translationsUpdateService = new(
                translationsCacheProvider,
                _environmentService,
                _apiHeadersProvider);

            _localizationProvider = new LocalizationProvider(
                _staticDataService,
                translationsCacheProvider,
                translationsUpdateService);

            Services.RegisterSingle<ILocalizationProvider>(_localizationProvider);

            _trackingService = new TrackingService(_environmentService, _apiHeadersProvider);
            Services.RegisterSingle<ITrackingService>(_trackingService);

            _campaignsProvider = new CampaignsProvider(_environmentService, _apiHeadersProvider, _localizationProvider);
            _resetManager.RegisterService(_campaignsProvider);
            Services.RegisterSingle<ICampaignsProvider>(_campaignsProvider);

            _engagementProvider = new EngagementProvider(
                _environmentService,
                _apiHeadersProvider,
                _localizationProvider,
                new TimerService());

            _resetManager.RegisterService(_engagementProvider);
            Services.RegisterSingle<IEngagementProvider>(_engagementProvider);

            _campaignsRefresherService = new CampaignsRefresherService(
                _sessionProvider,
                _campaignsProvider,
                _engagementProvider);

            _campaignActivationService = new CampaignActivationService(
                _environmentService,
                _apiHeadersProvider,
                _campaignsProvider,
                _trackingService,
                _campaignsRefresherService);

            Services.RegisterSingle<ICampaignActivationService>(_campaignActivationService);

            _mmpAttributionService = new MMPAttributionService();
        }

        private void RegisterUIAndController()
        {
            InitializationWizardFactory wizardFactory = new(_staticDataService, _sessionProvider);
            Services.RegisterSingle<IInitializationWizardFactory>(wizardFactory);

            InitializationWizardService initializationWizardService =
                new(
                    _staticDataService,
                    _sessionProvider,
                    _apiHeadersProvider,
                    _environmentService,
                    _nativePlugin,
                    _trackingService,
                    wizardFactory);

            OffersUrlBuilder offersUrlBuilder = new(_sessionProvider, _environmentService, _localizationProvider);

            OffersRoutingService offersRoutingService =
                new(
                    initializationWizardService,
                    _trackingService,
                    _nativePlugin,
                    _campaignActivationService,
                    offersUrlBuilder);

            IInitializeRequestBodyBuilder requestBodyBuilder = new InitializeRequestBodyBuilder(_staticDataService);

            InitializationService initializationService = new(
                _staticDataService,
                _sessionProvider,
                _nativePlugin,
                _apiHeadersProvider,
                _environmentService,
                _trackingService,
                _localizationProvider,
                _campaignsRefresherService,
                offersRoutingService,
                _pushNotificationService,
                requestBodyBuilder,
                _mmpAttributionService);

            Services.RegisterSingle<IOffersRoutingService>(offersRoutingService);

            TyrSDKPluginController tyrSDKPluginController = new(
                _staticDataService,
                _sessionProvider,
                _nativePlugin,
                _localizationProvider,
                initializationService,
                offersRoutingService,
                _campaignsRefresherService,
                _pushNotificationService,
                _mmpAttributionService);

            Services.RegisterSingle<ITyrSDKPluginController>(tyrSDKPluginController);
        }
    }
}
