#if UNITY_IOS && !UNITY_EDITOR
using System;
using TyrAds.Internal;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.iOS;

namespace TyrAds.iOS
{
    internal class IOSDeviceDataProvider
    {
        private const string IPadDevice = "iPad";
        private const string IPhoneDevice = "iPhone";
        private const string AppleBrand = "Apple";
        private const string InstallerStore = "App Store";

        public DeviceData FetchDeviceData(string jsonData)
        {
            if (TyrLog.IsTraceEnabled)
            {
                TyrLog.Debug($"Retrieved device data: {jsonData}", LogTag.Native);
            }
         
            try
            {
                DeviceData device = JsonConverter.FromJson<DeviceData>(jsonData);

                if (device == null)
            {
                    return PopulateWithUnitySystemInfo();
            }

                    device.platform = TyrConstants.Common.PlatformIOS;
                    device.sdkPlatform = TyrConstants.Common.SdkPlatformUnity;
                    device.apiVersion = TyrConstants.Sdk.ApiVersion;
                    device.sdkVersion = TyrConstants.Sdk.SdkVersion;

                TyrLog.Info("Successfully parsed device data from native plugin", LogTag.Native);

                return device;
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error parsing JSON device data: {ex.Message}", ex, LogTag.Native);
                return PopulateWithUnitySystemInfo();
            }
        }
        
        public DeviceData PopulateWithUnitySystemInfo()
        {
            DeviceData iosDevice = new()
            {
                // Common fields
                deviceId = SystemInfo.deviceUniqueIdentifier,
                device = SystemInfo.deviceModel.Contains(IPadDevice) ? IPadDevice : IPhoneDevice,
                brand = AppleBrand,
                model = SystemInfo.deviceModel,
                version = Application.version,
                platform = TyrConstants.Common.PlatformIOS,
                sdkPlatform = TyrConstants.Common.SdkPlatformUnity,
                apiVersion = TyrConstants.Sdk.ApiVersion,
                sdkVersion = TyrConstants.Sdk.SdkVersion,
                rooted = false,
                @virtual = Device.generation == DeviceGeneration.Unknown,
                product = SystemInfo.operatingSystemFamily.ToString(),
                // iOS OS and build info
                modelName = Device.generation.ToString(),
                deviceName = SystemInfo.deviceName,
                osLang = OsLanguageUtility.GetOsLanguageTag(),
                baseOs = SystemInfo.operatingSystem,
                releaseVersion = Device.systemVersion,
                build = Application.buildGUID,
                package = Application.identifier,
                installerStore = InstallerStore
            };

            return iosDevice;
        }
    }
}

#endif
