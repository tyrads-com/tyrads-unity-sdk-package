#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections.Generic;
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
using UnityEngine;

namespace TyrAds.Android
{
    internal sealed class AndroidPlugin : INativePlugin
    {
        private const string UnityPlayerClass = "com.unity3d.player.UnityPlayer";
        private const string CurrentActivityObjectName = "currentActivity";
        private const string TyrSDKAndroidPluginClassname = "com.tyrsdk.androidtyrsdkplugin.TyrSDKAndroidPlugin";
        private const string InitializeMethodName = "initialize";
        private const string PreloadWebViewMethodName = "preloadWebView";
        private const string HasUsageStatsPermissionName = "hasUsageStatsPermission";
        private const string RequestUsageStatsPermissionName = "requestUsageStatsPermission";
        private const string GetUsageStatsName = "getUsageStats";
        private const string FetchAdvertisingIdAsyncName = "fetchAdvertisingIdAsync";
        private const string GetAdvertisingIdFetchCompletedName = "getAdvertisingIdFetchCompleted";
        private const string GetAdvertisingIdName = "getAdvertisingId";
        private const string GetPlayIntegrityFetchCompletedName = "getPlayIntegrityFetchCompleted";
        private const string GetDeviceDataModelName = "getDeviceDataModel";
        private const string OpenWebViewMethodName = "openNativeWebView";
        private const string GetPlayIntegrityTokenMethodName = "getPlayIntegrityToken";
        private const string TyrNativeLogClassname = "com.tyrsdk.androidtyrsdkplugin.TyrNativeLog";
        private const string SetForwardMinLevelMethodName = "setForwardMinLevel";
        private const string AdvertisingIdAndroidConsent = "GAID";
        private const string DefaultAdId = "00000000-0000-0000-0000-000000000000";

        public event Action<UsageStatsRequestBody> PermitConsentUsageStatsGranted;

        private readonly IStaticDataService _staticDataService;
        private readonly AndroidDeviceDataProvider _androidDeviceDataProvider;
        private readonly IPushNotificationService _pushNotificationService;
        private readonly IAsyncPoller _poller;

        private AndroidJavaClass _unityPlayer;
        private AndroidJavaObject _activity;
        private AndroidJavaObject _tyrSDKAndroidPlugin;
        private int _nativeLogForwardPriority = -1;

        private bool IsInitialized { get; set; }

        public AndroidPlugin(IStaticDataService staticDataService, IPushNotificationService pushNotificationService, IAsyncPoller poller)
        {
            _pushNotificationService = pushNotificationService;
            _staticDataService = staticDataService;
            _androidDeviceDataProvider = new AndroidDeviceDataProvider();
            _poller = poller;
            Initialize();
        }

        public async Task<PlatformInitializationData> PerformPlatformInitializationAsync(CancellationToken cancellationToken)
        {
            if (!IsInitialized)
            {
                return new PlatformInitializationData(GetLimitedAdId(), new DeviceData(), null, isDegraded: true);
            }
            
            AdvertisingId advertisingId = await FetchAdvertisingIdAsync(cancellationToken);
            string playIntegrityResult = await GetPlayIntegrityTokenAsync(cancellationToken);
            _staticDataService.GoogleIntegrity = playIntegrityResult;
            DeviceData deviceData = FetchDeviceData();
            await _pushNotificationService.ResolvePermissionAsync(cancellationToken);
            string pushNotificationToken = await _pushNotificationService.GetTokenAsync();
            TyrLog.Info("Android Plugin data fetched", LogTag.Native);
            return new PlatformInitializationData(advertisingId, deviceData, pushNotificationToken);
        }

        public void PreloadWebView(string url)
        {
            try
            {
                _tyrSDKAndroidPlugin?.Call(PreloadWebViewMethodName, url);
                TyrLog.LogWithPayload(TyrLogLevels.Debug, new SanitizedLogPayload("Preload iframe.", url), LogTag.Native);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to preload WebView: {ex.Message}", ex, LogTag.Native);
            }
        }

        public void OpenWebView(string url)
        {
            ScreenOrientationPreference? orientation = _staticDataService.ScreenOrientationPref;
            string orientationString = ScreenOrientationPreferenceProvider.ToNativeString(orientation);
            _tyrSDKAndroidPlugin?.Call(OpenWebViewMethodName, url, orientationString);
            TyrLog.LogWithPayload(TyrLogLevels.Info, new SanitizedLogPayload($"Opening iframe. Orientation: {orientationString}", url), LogTag.Native);
        }

        public bool RequestPermission()
        {
            try
            {
                bool granted = _tyrSDKAndroidPlugin.Call<bool>(RequestUsageStatsPermissionName);
                TyrLog.Debug($"Manual tracking permission request result: {granted}", LogTag.Native);
                return granted;
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to Request Usage Stats Permission: {ex.Message}", ex, LogTag.Native);
                return false;
            }
        }

        public void HandleApplicationInFocus()
        {
            try
            {
                if (!_staticDataService.IsPrivacyPolicyAccepted)
                {
                    return;
                }

                bool isPermissionGranted = IsUsageStatsAccessPermissionGranted();
                _staticDataService.IsUsageStatsAccessGranted = isPermissionGranted;
                UsageStatsRequestBody usageStats = isPermissionGranted ? FetchUsageStats() : null;
                TyrLog.Debug("Notify UsageStats consent grant result.", LogTag.Native);
                PermitConsentUsageStatsGranted.TryToCall(usageStats);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to handle app focus change: {ex.Message}", ex, LogTag.Native);
            }
        }

        public void Dispose()
        {
            TyrLog.LogLevelChanged -= UpdateNativeLogForwardLevel;
        }

        private void Initialize()
        {
            try
            {
                _tyrSDKAndroidPlugin = new AndroidJavaObject(TyrSDKAndroidPluginClassname);
                TyrLog.LogLevelChanged += UpdateNativeLogForwardLevel;
                UpdateNativeLogForwardLevel();
                _unityPlayer = new AndroidJavaClass(UnityPlayerClass);
                _activity = _unityPlayer.GetStatic<AndroidJavaObject>(CurrentActivityObjectName);

                if (_activity == null)
                {
                    return;
                }

                IsInitialized = _tyrSDKAndroidPlugin.Call<bool>(InitializeMethodName, _activity);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to Initialize Android TyrSDK: {ex.Message}", ex, LogTag.Native);
            }
        }

        /// <summary>
        /// Tells the native plugin the lowest android.util.Log priority to send to Unity, so disabled levels are not sent.
        /// </summary>
        private void UpdateNativeLogForwardLevel()
        {
            int priority = LogLevelMapper.ToAndroidForwardPriority(TyrLog.LogLevel);

            if (priority == _nativeLogForwardPriority)
            {
                return;
            }

            try
            {
                using AndroidJavaClass nativeLog = new (TyrNativeLogClassname);
                nativeLog.CallStatic(SetForwardMinLevelMethodName, priority);
                _nativeLogForwardPriority = priority;
            }
            catch (Exception ex)
            {
                TyrLog.Warning($"Native log forwarding unavailable: {ex.Message}", LogTag.Native);
            }
        }

        private UsageStatsRequestBody FetchUsageStats()
        {
            List<UsageStats> stats = new();

            try
            {
                AndroidJavaObject statsProvider = _tyrSDKAndroidPlugin.Call<AndroidJavaObject>(GetUsageStatsName);
                stats = _androidDeviceDataProvider.FetchUsageStats(statsProvider);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error fetching usage stats data from Android: {ex.Message}", ex, LogTag.Native);
            }

            return new UsageStatsRequestBody(stats);
            }

        private async Task<AdvertisingId> FetchAdvertisingIdAsync(CancellationToken cancellationToken)
        {
            TyrLog.Debug("Fetching advertising id...", LogTag.Native);
            AdvertisingId noConsentAdId = GetLimitedAdId();

            try
            {
                await Awaiter.SwitchToMainThread();
                _tyrSDKAndroidPlugin.Call(FetchAdvertisingIdAsyncName);

                cancellationToken.ThrowIfCancellationRequested();

                bool fetchCompleted = await _poller.PollUntilAsync(
                    CheckAdvertisingIdCompletedAsync,
                    TimeSpan.FromSeconds(TyrConstants.Common.AdvertisingIdFetchTimeout),
                    TimeSpan.FromMilliseconds(200),
                    cancellationToken);

                if (!fetchCompleted)
                {
                    TyrLog.Error("Advertising id fetching time ends. Any adId was fetched", LogTag.Native);
                }

                await Awaiter.SwitchToMainThread();
                string adId = _tyrSDKAndroidPlugin.Call<string>(GetAdvertisingIdName);

                if (string.IsNullOrEmpty(adId))
                {
                    TyrLog.Debug("AdId is empty. No consent AdId will used.", LogTag.Native);
                    return noConsentAdId;
                }

                TyrLog.Debug("Valid AdId fetched.", LogTag.Native);
                return new AdvertisingId(adId, AdvertisingIdAndroidConsent);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed while fetching AdId:: {ex.Message}", ex, LogTag.Native);
                return noConsentAdId;
            }
        }

        private async Task<bool> CheckAdvertisingIdCompletedAsync()
        {
            await Awaiter.SwitchToMainThread();
            return _tyrSDKAndroidPlugin.Call<bool>(GetAdvertisingIdFetchCompletedName);
        }

        private async Task<string> GetPlayIntegrityTokenAsync(CancellationToken cancellationToken)
        {
            TyrLog.Debug("Waiting for Google Integrity...", LogTag.Native);

            try
            {
                bool fetchCompleted = await _poller.PollUntilAsync(
                    CheckPlayIntegrityCompletedAsync,
                    TimeSpan.FromSeconds(TyrConstants.Common.PlayIntegrityFetchTimeout),
                    TimeSpan.FromMilliseconds(200),
                    cancellationToken);

                if (!fetchCompleted)
                {
                    TyrLog.Error("Play Integrity token fetch timed out.", LogTag.Native);
                    return null;
                }

                string fetchResult = _tyrSDKAndroidPlugin.Call<string>(GetPlayIntegrityTokenMethodName);

                if (fetchResult.StartsWith(TyrConstants.Common.ErrorPrefix))
                {
                    TyrLog.Error($"Play Integrity request ends with error: {fetchResult}", LogTag.Native);
                    return null;
                }

                TyrLog.Debug("Google Integrity fetching completed.", LogTag.Native);
                return fetchResult;
            }
            catch (Exception ex)
            {
                TyrLog.Exception("Failed while fetching Play Integrity Token: ", ex, LogTag.Native);
                return null;
            }
        }

        private async Task<bool> CheckPlayIntegrityCompletedAsync()
        {
            await Awaiter.SwitchToMainThread();
            return _tyrSDKAndroidPlugin.Call<bool>(GetPlayIntegrityFetchCompletedName);
        }

        private DeviceData FetchDeviceData()
        {
            DeviceData device = new();
            
            try
            {
                AndroidJavaObject deviceDataObject =
                    _tyrSDKAndroidPlugin.Call<AndroidJavaObject>(GetDeviceDataModelName);
                device = _androidDeviceDataProvider.FetchDeviceData(deviceDataObject);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error fetching device data from Android: {ex.Message}", ex, LogTag.Native);
            }

            return device;
        }

        private bool IsUsageStatsAccessPermissionGranted()
        {
            try
            {
                return _tyrSDKAndroidPlugin.Call<bool>(HasUsageStatsPermissionName);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to Check Usage Stats Permission: {ex.Message}", ex, LogTag.Native);
                return false;
            }
        }
        
        private static AdvertisingId GetLimitedAdId()
        {
            return new AdvertisingId(DefaultAdId, AdvertisingIdAndroidConsent);
        }
    }
}

#endif
