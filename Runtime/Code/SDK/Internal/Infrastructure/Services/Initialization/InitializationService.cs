using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;
using TyrAds.Internal.Infrastructure.Services.CampaignsRefresher;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.MMP;
using TyrAds.Internal.Infrastructure.Services.OffersRouting;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Initialization
{
    internal class InitializationService : IInitializationService
    {
        private const int BlockedUserResponseCode = 403;

        private readonly IStaticDataService _staticDataService;
        private readonly ISessionRegistrator _sessionProvider;
        private readonly INativePlugin _nativePlugin;
        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly IEnvironmentService _environmentService;
        private readonly ITrackingService _trackingService;
        private readonly ILocalizationProvider _localizationProvider;
        private readonly ICampaignsRefresherService _campaignsRefresherService;
        private readonly IOffersRoutingService _offersRoutingService;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IInitializeRequestBodyBuilder _requestBodyBuilder;
        private readonly IMMPAttributionService _mmpAttributionService;

        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public InitializationService(
            IStaticDataService staticDataService,
            ISessionRegistrator sessionProvider,
            INativePlugin nativePlugin,
            IApiHeadersProvider apiHeadersProvider,
            IEnvironmentService environmentService,
            ITrackingService trackingService,
            ILocalizationProvider localizationProvider,
            ICampaignsRefresherService campaignsRefresherService,
            IOffersRoutingService offersRoutingService,
            IPushNotificationService pushNotificationService,
            IInitializeRequestBodyBuilder requestBodyBuilder,
            IMMPAttributionService mmpAttributionService)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;
            _nativePlugin = nativePlugin;
            _apiHeadersProvider = apiHeadersProvider;
            _environmentService = environmentService;
            _trackingService = trackingService;
            _localizationProvider = localizationProvider;
            _campaignsRefresherService = campaignsRefresherService;
            _offersRoutingService = offersRoutingService;
            _pushNotificationService = pushNotificationService;
            _requestBodyBuilder = requestBodyBuilder;
            _mmpAttributionService = mmpAttributionService;
        }

        public async Task<LoginResult> InitializeAsync(LoginData loginData, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SessionConfig sessionConfig = _sessionProvider.RegisteredSessionConfig;

            if (loginData == null)
            {
                TyrLog.Error("Failed to initialize TyrAdsSDK, no login data was provided.", LogTag.Auth);
                return new LoginResult(LoginErrorCode.MissingLoginData);
            }

            if (sessionConfig == null)
            {
                TyrLog.Error("Failed to initialize TyrAdsSDK, no credential was registered.", LogTag.Auth);
                return new LoginResult(LoginErrorCode.MissingCredentials);
            }

            if (_sessionProvider.IsInitialized)
            {
                TyrLog.Warning("TyrAdsSDK has already initialized.", LogTag.Auth);
                return new LoginResult(LoginErrorCode.AlreadyInitialized);
            }

            Task<PlatformInitializationData> platformInitTask =
                _nativePlugin.PerformPlatformInitializationAsync(cancellationToken);

            Task<TyradsMediaSourceInfo> mediaSourceTask = ResolveMediaSourceInfoAsync(loginData, cancellationToken);

            await Task.WhenAll(platformInitTask, mediaSourceTask);

            PlatformInitializationData platformInitializationData = platformInitTask.Result;
            TyradsMediaSourceInfo mediaSourceInfo = mediaSourceTask.Result;

            if (platformInitializationData.IsDegraded)
            {
                return new LoginResult(LoginErrorCode.NativePluginNotInitialized);
            }

            cancellationToken.ThrowIfCancellationRequested();

            InitializeRequestBody requestDto = _requestBodyBuilder.Build(
                loginData,
                platformInitializationData,
                mediaSourceInfo);

            return await SendInitializeRequestAsync(requestDto, sessionConfig, cancellationToken);
        }

        private Task<TyradsMediaSourceInfo> ResolveMediaSourceInfoAsync(
            LoginData loginData,
            CancellationToken cancellationToken)
        {
            if (loginData.MediaSourceInfo != null)
            {
                return Task.FromResult(loginData.MediaSourceInfo);
            }

            return _mmpAttributionService.ResolveAsync(
                TyrConstants.Common.MediaSourceResolveTimeoutMs,
                cancellationToken);
        }

        private async Task<LoginResult> SendInitializeRequestAsync(
            InitializeRequestBody requestDto,
            SessionConfig sessionConfig,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();

            ResponseResult<TyrResponse<InitializeData>> initResponse =
                await SendInitializationRequestAsync(requestDto, sessionConfig, cancellationToken);

            if (IsBlockedUserResponse(initResponse))
            {
                return CompleteBlockedInitialization(initResponse.Response.data);
            }

            if (initResponse.StatusCode != ResponseStatusCode.Success)
            {
                TyrLog.Error(
                    $"Initial TyrAds initialization failed with status {initResponse.StatusCode}",
                    LogTag.Auth);

                return new LoginResult(initResponse.StatusCode.MapToLoginErrorCode(), initResponse.ErrorMessage);
            }

            if (!string.IsNullOrEmpty(initResponse.Response?.data?.token))
            {
                return CompleteInitialization(initResponse);
            }

            TyrLog.Error("Initial TyrAds initialization failed: response missing session token", LogTag.Auth);
            return new LoginResult(LoginErrorCode.RequestFailed, initResponse.ErrorMessage);
        }

        private Task<ResponseResult<TyrResponse<InitializeData>>> SendInitializationRequestAsync(
            InitializeRequestBody requestDto,
            SessionConfig credential,
            CancellationToken cancellationToken)
        {
            Dictionary<string, string> initialApiHeaders = _apiHeadersProvider.GetInitialApiHeaders(credential);
            InitializeRequest request = new(requestDto, initialApiHeaders);

            Task<ResponseResult<TyrResponse<InitializeData>>> result =
                CommunicationService.SendMessageAsync<InitializeRequest, TyrResponse<InitializeData>>(
                    request,
                    true,
                    cancellationToken,
                    true);

            return result;
        }

        private LoginResult CompleteBlockedInitialization(InitializeData data)
        {
            _sessionProvider.RegisterBlockedSession(data.token);
            TyrLog.Warning("TyrAds initialization rejected, user is blocked.", LogTag.Auth);

            return new LoginResult(new LoginBlockedData(data.accessStatus, data.messageKey));
        }

        private LoginResult CompleteInitialization(ResponseResult<TyrResponse<InitializeData>> initResponse)
        {
            InitializeData data = initResponse.Response.data;
            string publisherUserId = data.accountInfo?.publisherUserId;
            _sessionProvider.RegisterSession(data);

            if (!_sessionProvider.IsInitialized)
            {
                TyrLog.Error("TyrAds service initialization failed for all sessions.", LogTag.Auth);
                return new LoginResult(LoginErrorCode.SessionRegistrationFailed);
            }

            _staticDataService.UserId = publisherUserId;
            _localizationProvider.RefreshTranslations(_sessionProvider.CurrentSession);
            _trackingService.SendTrackingEvent(TyrConstants.TrackingEvents.Initialized);
            _campaignsRefresherService.Refresh();
            _pushNotificationService.CheckPendingDeepLink(_offersRoutingService);

            TyrLog.Info("TyrAds initialized successfully", LogTag.Auth);
            return new LoginResult(true);
        }

        private static bool IsBlockedUserResponse(ResponseResult<TyrResponse<InitializeData>> initResponse)
        {
            return initResponse.Response?.code == BlockedUserResponseCode &&
                !string.IsNullOrEmpty(initResponse.Response.data?.token);
        }
    }
}
