using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Utility;
using UnityEngine;
using Object = UnityEngine.Object;

namespace TyrAds.Internal.Infrastructure.PlatformPlugins
{
    internal class EditorPlugin : INativePlugin
    {
        private const string EditorAdvertisingId = "ed7b8c7c-0c05-4810-b734-91969e5eef8f";
        private const string EditorAdvertisingIdType = "OTHER";
        private const string TimestampFormat = "yyyy-MM-dd HH:mm:ss";

        public event Action<UsageStatsRequestBody> PermitConsentUsageStatsGranted;

        private readonly IStaticDataService _staticDataService;

        private bool _isOfferwallsOpened;

        private NativePluginCallbackReceiver NativePluginCallbackReceiver
        {
            get
            {
                NativePluginCallbackReceiver nativePluginCallbackReceiver =
                    Object.FindObjectOfType<NativePluginCallbackReceiver>();

                if (nativePluginCallbackReceiver != null)
                {
                    return nativePluginCallbackReceiver;
                }

                TyrLog.Error($"Can't find object of {typeof(NativePluginCallbackReceiver)}", LogTag.Native);
                return null;
            }
        }

        public EditorPlugin(IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;
        }

        public Task<PlatformInitializationData> PerformPlatformInitializationAsync(CancellationToken cancellationToken)
        {
            AdvertisingId advertiserId = new(EditorAdvertisingId, EditorAdvertisingIdType);
            DeviceData deviceData = FetchDeviceData();
            PlatformInitializationData platformInitializationData = new(advertiserId, deviceData, null);

            return Task.FromResult(platformInitializationData);
        }

        public void PreloadWebView(string uri)
        {
            TyrLog.Verbose("No preload function available for Editor plugin", LogTag.Native);
        }

        public void OpenWebView(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                TyrLog.Error("URL cannot be null or empty", LogTag.Native);
                NativePluginCallbackReceiver?.HandleFrameFailed(OfferwallFailReason.InvalidConfiguration);
                return;
            }

            Application.OpenURL(url);
            _isOfferwallsOpened = true;
            NativePluginCallbackReceiver?.HandleFrameOpened();
        }

        public bool RequestPermission()
        {
            TyrLog.Verbose("Requesting permission: Usage Stats permission", LogTag.Native);
            _staticDataService.IsUsageStatsAccessGranted = true;
            PermitConsentUsageStatsGranted.TryToCall(null);

            return true;
        }

        public void HandleApplicationInFocus()
        {
            if (!_isOfferwallsOpened)
            {
                return;
            }

            _isOfferwallsOpened = false;
            NativePluginCallbackReceiver?.HandleFrameClosed();
        }

        public void Dispose()
        {
        }

        private static DeviceData FetchDeviceData()
        {
            DeviceData device = new()
            {
                deviceId = SystemInfo.deviceUniqueIdentifier,
                device = SystemInfo.deviceModel,
                brand = SystemInfo.deviceModel,
                model = SystemInfo.deviceModel,
                version = Application.version,
                platform = TyrConstants.Common.SdkPlatformUnity,
                sdkPlatform = TyrConstants.Common.SdkPlatformUnity,
                apiVersion = TyrConstants.Sdk.ApiVersion,
                sdkVersion = TyrConstants.Sdk.SdkVersion,
                rooted = false,
                @virtual = true,
                product = SystemInfo.operatingSystemFamily.ToString(),
                modelName = SystemInfo.deviceModel,
                deviceName = SystemInfo.deviceName,
                osLang = OsLanguageUtility.GetOsLanguageTag(),
                baseOs = SystemInfo.operatingSystem,
                releaseVersion = SystemInfo.operatingSystem,
                build = Application.buildGUID,
                package = Application.identifier,
                screenDensity = Screen.dpi.ToString(CultureInfo.InvariantCulture),
                screenHeight = Screen.height.ToString(),
                screenWidth = Screen.width.ToString(),
                timeZone = TimeZoneInfo.Local.Id,
                timeZoneOffset = (float)TimeZoneInfo.Local.GetUtcOffset(DateTime.Now).TotalHours,
                systemTime = DateTime.Now.ToString(TimestampFormat),
            };

            return device;
        }
    }
}
