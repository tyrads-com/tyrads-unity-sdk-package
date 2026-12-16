#if UNITY_IOS && !UNITY_EDITOR
using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal;
using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Utility;
using Object = UnityEngine.Object;

namespace TyrAds.iOS
{
    internal sealed class IOSPlugin : INativePlugin
    {
        private const string DllReference = "__Internal";
        private const string ZeroAdId = "00000000-0000-0000-0000-000000000000";
        private const string UnknownStatus = "unknown";
        private const string AdvertisingIdIosConsent = "IDFA";
        private const string AdvertisingIdIosNoConsent = "OTHER";
        private const int TrackingPermissionTimeoutSeconds = 25;

        public event Action<UsageStatsRequestBody> PermitConsentUsageStatsGranted;
        private delegate void LanguageChangeCallback(string languageCode);
        private delegate void OfferwallOpenedCallback();
        private delegate void OfferwallClosedCallback();
        private delegate void OfferwallFailedCallback(string reasonCode);
        private delegate void TrackingAuthorizationCallback(string status);
        private delegate void NativeLogCallback(string payload);

        [DllImport(DllReference)]
        private static extern bool tyrads_initialize();

        [DllImport(DllReference)]
        private static extern void tyrads_fetchAdvertisingIdAsync();

		[DllImport(DllReference)]
        private static extern void tyrads_requestTrackingAuthorization(TrackingAuthorizationCallback callback);

        [DllImport(DllReference)]
        private static extern void tyrads_registerNativeLogCallback(NativeLogCallback callback);

        [DllImport(DllReference)]
        private static extern void tyrads_setNativeLogLevels(int levels);

        [DllImport(DllReference)]
        private static extern bool tyrads_getAdvertisingIdFetchCompleted();

        [DllImport(DllReference)]
        private static extern IntPtr tyrads_getAdvertisingId();

        [DllImport(DllReference)]
        private static extern IntPtr tyrads_getDeviceData();

        [DllImport(DllReference)]
        private static extern void tyrads_preloadNativeWebView(string url);
        
        [DllImport(DllReference)]
        private static extern void tyrads_openNativeWebView(string url, string orientationPreference);

        [DllImport(DllReference)]
        private static extern bool tyrads_hasAppTrackingPermission();

        [DllImport(DllReference)]
        private static extern void tyrads_registerLanguageChangeCallback(LanguageChangeCallback callback);

        [DllImport(DllReference)]
        private static extern void tyrads_registerOfferwallOpenedCallback(OfferwallOpenedCallback callback);

        [DllImport(DllReference)]
        private static extern void tyrads_registerOfferwallClosedCallback(OfferwallClosedCallback callback);

        [DllImport(DllReference)]
        private static extern void tyrads_registerOfferwallFailedCallback(OfferwallFailedCallback callback);

        [DllImport(DllReference)]
        private static extern bool tyrads_requestAppTrackingPermission();

        [DllImport(DllReference)]
        private static extern bool tyrads_isLimitAdTrackingEnabled();

        private readonly IOSDeviceDataProvider _iosDeviceDataProvider = new();
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IStaticDataService _staticDataService;
        private readonly IAsyncPoller _poller;
        
        private static NativePluginCallbackReceiver _nativePluginCallbackReceiver;
        private static TaskCompletionSource<string> _trackingAuthorizationResult;
        
        private bool IsInitialized { get; set; }
        
        private static NativePluginCallbackReceiver NativePluginCallbackReceiver
        {
            get
            {
                if (_nativePluginCallbackReceiver == null)
                {
                    _nativePluginCallbackReceiver = Object.FindObjectOfType<NativePluginCallbackReceiver>();
                }
                
                if (_nativePluginCallbackReceiver == null)
                {
                    TyrLog.Error($"Can't find object of {typeof(NativePluginCallbackReceiver)}", LogTag.Native);
                }

                return _nativePluginCallbackReceiver;
            }
        }

        public IOSPlugin(IStaticDataService staticDataService, IPushNotificationService pushNotificationService, IAsyncPoller poller)
        {
            _staticDataService = staticDataService;
            _pushNotificationService = pushNotificationService;
            _poller = poller;
            Initialize();
        }

        public async Task<PlatformInitializationData> PerformPlatformInitializationAsync(CancellationToken cancellationToken)
        {
            if (!IsInitialized)
            {
                AdvertisingId fallbackAdvertisingId =
                    GetAdvertisingIdFailFallback("Can't execute iOS functions until Initialize() is called.");
                return new PlatformInitializationData(fallbackAdvertisingId, new DeviceData(), null, isDegraded: true);
            }
            
            TyrLog.Debug("Fetching advertising id...", LogTag.Native);
            AdvertisingId advertisingId = await FetchAdvertisingIdAsync(cancellationToken);
            DeviceData deviceData = FetchDeviceData();
            TyrLog.Debug("Initialize push notifications...", LogTag.Native);
            await _pushNotificationService.ResolvePermissionAsync(cancellationToken);
            string pushNotificationToken = await _pushNotificationService.GetTokenAsync();
            TyrLog.Info("iOS Plugin data fetched", LogTag.Native);
            return new PlatformInitializationData(advertisingId, deviceData, pushNotificationToken);
        }

        public void PreloadWebView(string url)
        {
            try
            {
                if (!IsInitialized)
                {
                    TyrLog.Error("Can't execute iOS functions until Initialize() is called.", LogTag.Native);
                    return;
                }
                
                if (string.IsNullOrEmpty(url))
                {
                    TyrLog.Error("URL cannot be null or empty", LogTag.Native);
                    return;
                }
                
                tyrads_preloadNativeWebView(url);
                TyrLog.LogWithPayload(TyrLogLevels.Debug, new SanitizedLogPayload("Preload iframe.", url), LogTag.Native);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to preload iframe: {ex.Message}", ex, LogTag.Native);
            }
        }

        public void OpenWebView(string url)
        {
            try
            {
                if (!IsInitialized)
                {
                    TyrLog.Error("Can't execute iOS functions until Initialize() is called.", LogTag.Native);
                    NativePluginCallbackReceiver?.HandleFrameFailed(OfferwallFailReason.NativePluginUnavailable);
                    return;
                }

                if (string.IsNullOrEmpty(url))
                {
                    TyrLog.Error("URL cannot be null or empty", LogTag.Native);
                    return;
                }
                
                ScreenOrientationPreference? orientation = _staticDataService.ScreenOrientationPref;
                string orientationString = ScreenOrientationPreferenceProvider.ToNativeString(orientation);
                
                tyrads_openNativeWebView(url, orientationString);
                TyrLog.LogWithPayload(TyrLogLevels.Info, new SanitizedLogPayload($"Opening iframe. Orientation: {orientationString}", url), LogTag.Native);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to open iframe: {ex.Message}", ex, LogTag.Native);
            }
        }

        public bool RequestPermission()
        {
            try
            {
                if (!IsInitialized)
                {
                    TyrLog.Error("Can't execute iOS functions until Initialize() is called.", LogTag.Native);
                    return false;
                }
                
                bool granted = tyrads_requestAppTrackingPermission();
                TyrLog.Debug($"Manual tracking permission request result: {granted}", LogTag.Native);
                return granted;
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to request tracking permission: {ex.Message}", ex, LogTag.Native);
                return false;
            }
        }

        public void HandleApplicationInFocus()
        {
        }

        public void Dispose()
        {
            TyrLog.LogLevelChanged -= UpdateNativeLogLevels;
        }

        private void Initialize()
        {
            try
            {
                // Before init, so startup logs are filtered and forwarded.
                TyrLog.LogLevelChanged += UpdateNativeLogLevels;
                UpdateNativeLogLevels();
                tyrads_registerNativeLogCallback(OnNativeLogFromNative);
                IsInitialized = tyrads_initialize();
                
                if (IsInitialized)
                {
                    tyrads_registerLanguageChangeCallback(OnLanguageChangedFromNative);
                    tyrads_registerOfferwallOpenedCallback(OnOfferwallOpenedFromNative);
                    tyrads_registerOfferwallClosedCallback(OnOfferwallClosedFromNative);
                    tyrads_registerOfferwallFailedCallback(OnOfferwallFailedFromNative);
                    TyrLog.Debug("iOS Plugin initialized", LogTag.Native);
                }
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to Initialize iOS TyrSDK: {ex.Message}", ex, LogTag.Native);
            }
        }

        /// <summary>
        /// Tells the native plugin which TyrLogLevels flags to forward, so disabled levels never cross into managed code.
        /// The flag values are shared with TyrNativeLog.Levels in UnityTyrSDKBridge.swift.
        /// </summary>
        private void UpdateNativeLogLevels()
        {
            try
            {
                tyrads_setNativeLogLevels((int)TyrLog.LogLevel);
            }
            catch (Exception ex)
            {
                TyrLog.Warning($"Native log forwarding unavailable: {ex.Message}", LogTag.Native);
            }
        }

        private async Task<AdvertisingId> FetchAdvertisingIdAsync(CancellationToken cancellationToken)
        {
            try
            {
                await RequestTrackingAuthorizationAsync(cancellationToken);
                await Awaiter.SwitchToMainThread();
                tyrads_fetchAdvertisingIdAsync();

                cancellationToken.ThrowIfCancellationRequested();

                bool fetchCompleted = await _poller.PollUntilAsync(
                    () => Task.FromResult(tyrads_getAdvertisingIdFetchCompleted()),
                    TimeSpan.FromSeconds(TyrConstants.Common.AdvertisingIdFetchTimeout),
                    TimeSpan.FromMilliseconds(200),
                    cancellationToken);

                if (!fetchCompleted)
                {
                    return GetAdvertisingIdFailFallback("Advertising id fetching time ends. No AdId was fetched.");
                }

                return await FetchAdvertisingIdAsync();
            }
            catch (Exception exception)
            {
                return GetAdvertisingIdFailFallback($"Failed to fetch advertising id async method from native plugin: {exception.Message}");
            }
        }

        private async Task RequestTrackingAuthorizationAsync(CancellationToken cancellationToken)
        {
            await Awaiter.SwitchToMainThread();

            TaskCompletionSource<string> answerSource = new(TaskCreationOptions.RunContinuationsAsynchronously);
            _trackingAuthorizationResult = answerSource;

            try
            {
                tyrads_requestTrackingAuthorization(OnTrackingAuthorizationResultFromNative);

                Task timeoutTask =
                    Task.Delay(TimeSpan.FromSeconds(TrackingPermissionTimeoutSeconds), cancellationToken);
                Task completedTask = await Task.WhenAny(answerSource.Task, timeoutTask);

                if (completedTask != answerSource.Task)
            {
                TyrLog.Warning(
                        $"ATT answer was not received within {TrackingPermissionTimeoutSeconds}s. Proceeding with the current status.",
                    LogTag.Native);
                    return;
                }

                TyrLog.Debug($"ATT status after login request: {answerSource.Task.Result}", LogTag.Native);
            }
            finally
            {
                _trackingAuthorizationResult = null;
            }
        }

        [AOT.MonoPInvokeCallback(typeof(TrackingAuthorizationCallback))]
        private static void OnTrackingAuthorizationResultFromNative(string status)
        {
            _trackingAuthorizationResult?.TrySetResult(status ?? UnknownStatus);
        }

        private async Task<AdvertisingId> FetchAdvertisingIdAsync()
        {
            string adId = await MarshalAdvertisingIdOrDefaultAsync();
            bool invalidAdId = string.IsNullOrEmpty(adId) || adId == ZeroAdId;

            if (invalidAdId)
            {
                return GetAdvertisingIdFailFallback("Invalid AdId.");
            }

            bool isLimitAdTrackingEnabled = tyrads_isLimitAdTrackingEnabled();
            TyrLog.Debug($"Valid AdId fetched. Limit Ad tracking is enabled: {isLimitAdTrackingEnabled}", LogTag.Native);
            string adIdType = isLimitAdTrackingEnabled ? AdvertisingIdIosNoConsent : AdvertisingIdIosConsent;
            return new AdvertisingId(adId, adIdType);
        }

        private AdvertisingId GetAdvertisingIdFailFallback(string errorMessage)
        {
            string fallbackId = GetIdfvFromDeviceData();
            TyrLog.Error($"{errorMessage} FallbackId will use", LogTag.Native);
            AdvertisingId advertisingId = new(fallbackId, AdvertisingIdIosNoConsent);
            return advertisingId;
        }

        private string GetIdfvFromDeviceData()
        {
            try
            {
                DeviceData deviceData = FetchDeviceData();
                if (deviceData != null)
                {
                    string idfv = deviceData.identifierForVendor;

                    if (string.IsNullOrEmpty(idfv))
                    {
                        TyrLog.Debug("Vendor IDFV is not defined. Use ZeroAdId", LogTag.Native);
                        return ZeroAdId;
                    }

                    TyrLog.Debug("Retrieved vendor IDFV as fallback", LogTag.Native);
                    return idfv;
                }
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error getting IDFV from device data: {ex.Message}", ex, LogTag.Native);
            }
            return ZeroAdId;
        }

        private DeviceData FetchDeviceData()
        {
            DeviceData device;

            try
            {
                IntPtr deviceDataPtr = tyrads_getDeviceData();
                if (deviceDataPtr != IntPtr.Zero)
                {
                    string jsonData = Marshal.PtrToStringAnsi(deviceDataPtr) ?? TyrConstants.Common.EmptyJson;
                    device = _iosDeviceDataProvider.FetchDeviceData(jsonData);
                    return device;
                }
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error fetching device data from iOS: {ex.Message}", ex, LogTag.Native);
            }

            TyrLog.Warning("No device data received from native plugin, using Unity system info", LogTag.Native);
            device = _iosDeviceDataProvider.PopulateWithUnitySystemInfo();
            return device;
        }

        private static async Task<string> MarshalAdvertisingIdOrDefaultAsync()
        {
            await Awaiter.SwitchToMainThread();
            IntPtr ptr = tyrads_getAdvertisingId();
            string adId = ZeroAdId;

            if (ptr == IntPtr.Zero)
            {
                return adId;
            }

            try
            {
                adId = Marshal.PtrToStringAnsi(ptr) ?? ZeroAdId;
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error marshaling advertising ID: {ex.Message}", ex, LogTag.Native);
                adId = ZeroAdId;
            }

            return adId;
        }

        [AOT.MonoPInvokeCallback(typeof(NativeLogCallback))]
        private static void OnNativeLogFromNative(string payload)
        {
            NativePluginCallbackReceiver.ForwardNativeLog(payload);
        }

        [AOT.MonoPInvokeCallback(typeof(LanguageChangeCallback))]
        private static void OnLanguageChangedFromNative(string languageCode)
        {
            TyrSDKPlugin.Instance?.SetLanguage(languageCode);
        }

        [AOT.MonoPInvokeCallback(typeof(OfferwallOpenedCallback))]
        private static void OnOfferwallOpenedFromNative()
        {
            NativePluginCallbackReceiver?.HandleFrameOpened();
        }

        [AOT.MonoPInvokeCallback(typeof(OfferwallClosedCallback))]
        private static void OnOfferwallClosedFromNative()
        {
            NativePluginCallbackReceiver?.HandleFrameClosed();
        }

        [AOT.MonoPInvokeCallback(typeof(OfferwallFailedCallback))]
        private static void OnOfferwallFailedFromNative(string reasonCode)
        {
            NativePluginCallbackReceiver?.HandleFrameFailed(reasonCode);
        }
    }
}

#endif
