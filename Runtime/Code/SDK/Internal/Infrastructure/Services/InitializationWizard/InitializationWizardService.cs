using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.Factories;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using TyrAds.Internal.UI.InitializationWizard;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.InitializationWizard
{
    internal class InitializationWizardService : IInitializationWizardService
    {
        private readonly IStaticDataService _staticDataService;
        private readonly ISessionProvider _sessionProvider;
        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly IEnvironmentService _environmentService;
        private readonly INativePlugin _nativePlugin;
        private readonly ITrackingService _trackingService;
        private readonly IInitializationWizardFactory _wizardFactory;

        private IInitializationWizard _initializationWizard;
        private TaskCompletionSource<bool> _wizardCompletionSource;

        private bool IsInitialized => _sessionProvider.IsInitialized;
        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public InitializationWizardService(
            IStaticDataService staticDataService,
            ISessionProvider sessionProvider,
            IApiHeadersProvider apiHeadersProvider,
            IEnvironmentService environmentService,
            INativePlugin nativePlugin,
            ITrackingService trackingService,
            IInitializationWizardFactory wizardFactory)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;
            _apiHeadersProvider = apiHeadersProvider;
            _environmentService = environmentService;
            _nativePlugin = nativePlugin;
            _trackingService = trackingService;
            _wizardFactory = wizardFactory;
        }

        public void Dispose()
        {
            DestroyWizard();
        }

        public async Task<bool> ValidateInitializationWizardCompletedAsync()
        {
            if (_sessionProvider.IsBlocked)
            {
                return true;
            }

            if (!IsInitialized)
            {
                TyrLog.Error("Attempt to open Initialization Wizard without token.", LogTag.Auth);

                return false;
            }

            if (_staticDataService.IsUserDataObtained())
            {
                return true;
            }

            bool isSuccessful = await ShowUserInitializationAsync();

            if (!isSuccessful)
            {
                TyrLog.Warning("Initialization Wizard rejected", LogTag.Auth);
            }

            DestroyWizard();

            return isSuccessful;
        }

        private Task<bool> ShowUserInitializationAsync()
        {
            CreateWizard();
            _wizardCompletionSource = new TaskCompletionSource<bool>();
            _initializationWizard?.ShowInitializationUI();

            return _wizardCompletionSource.Task;
        }

        private void CreateWizard()
        {
            DestroyWizard();
            _initializationWizard = _wizardFactory.CreateInitializationWizard();

            if (_initializationWizard == null)
            {
                return;
            }

            _nativePlugin.PermitConsentUsageStatsGranted += OnPermitConsentUsageStatsGranted;
            _initializationWizard.Rejected += OnRejected;
            _initializationWizard.UsageStatsPermissionRequested += OnRequestUsageStatsPermissionEvent;
            _initializationWizard.InitializationCompleted += OnInitializationCompleted;
        }

        private void DestroyWizard()
        {
            if (_initializationWizard == null)
            {
                return;
            }

            _nativePlugin.PermitConsentUsageStatsGranted -= OnPermitConsentUsageStatsGranted;
            _initializationWizard.Rejected -= OnRejected;
            _initializationWizard.UsageStatsPermissionRequested -= OnRequestUsageStatsPermissionEvent;
            _initializationWizard.InitializationCompleted -= OnInitializationCompleted;
            _initializationWizard.Dispose();
            _initializationWizard = null;
        }

        private void PostUsageStats(UsageStatsRequestBody usageStatsRequestBody)
        {
            if (usageStatsRequestBody is not { Count: > 0, })
            {
                return;
            }

            UsageStatsRequest request = new(usageStatsRequestBody, _apiHeadersProvider.GetCommonApiHeaders());
            CommunicationService.SendMessageAsync(request, CancellationToken.None).Forget();
        }

        private void OnInitializationCompleted()
        {
            _wizardCompletionSource?.SetResult(true);
        }

        private void OnPermitConsentUsageStatsGranted(UsageStatsRequestBody usageStatsRequestBody)
        {
            PostUsageStats(usageStatsRequestBody);

            if (_staticDataService.IsUsageStatsAccessGranted)
            {
                if (!string.IsNullOrEmpty(_staticDataService.UserId))
                {
                    _trackingService.SendTrackingEvent(TyrConstants.TrackingEvents.UsageDataGranted);
                }
            }

            _initializationWizard?.PermitConsentUsageStatsGranted();
        }

        private void OnRejected()
        {
            _wizardCompletionSource?.SetResult(false);
            _wizardCompletionSource = null;
        }

        private void OnRequestUsageStatsPermissionEvent()
        {
            _nativePlugin.RequestPermission();
        }
    }
}
