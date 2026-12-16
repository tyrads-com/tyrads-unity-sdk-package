#if UNITY_ANDROID && !UNITY_EDITOR
using System;
using System.Collections.Generic;
using TyrAds.Internal;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Stats;
using UnityEngine;

namespace TyrAds.Android
{
    internal class AndroidDeviceDataProvider
    {
        private const string SizeMethodName = "size";
        private const string GetMethodName = "get";
        private const string PackageNameMethodName = "getPackageName";
        private const string TotalTimeMethodName = "getTotalTimeInForeground";
        private const string FirstTimeStampMethodName = "getFirstTimeStamp";
        private const string LastTimeStampMethodName = "getLastTimeStamp";
        private const string LastTimeUsedMethodName = "getLastTimeUsed";
        private const string PackageNameFieldName = "packageName";
        private const string VirtualFieldName = "isVirtual";

        public List<UsageStats> FetchUsageStats(AndroidJavaObject usageStatsNativeProvider)
        {
            List<UsageStats> result = new();
            
            if (usageStatsNativeProvider == null)
            {
                TyrLog.Warning("No usage stats data provider received from Android", LogTag.Native);
                return result;
            }

            try
            {
                int size = usageStatsNativeProvider.Call<int>(SizeMethodName);

                for (int i = 0; i < size; i++)
                {
                    CreateUsageStatsFromJavaObject(usageStatsNativeProvider, i, result);
                }
                
                TyrLog.Debug("Successfully fetched usage stats data from Android", LogTag.Native);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error fetching usage stats data from Android: {ex.Message}", ex, LogTag.Native);
            }

            return result;
        }

        private static void CreateUsageStatsFromJavaObject(AndroidJavaObject usageStatsNativeProvider, int i, List<UsageStats> result)
        {
            using AndroidJavaObject usageStat = usageStatsNativeProvider.Call<AndroidJavaObject>(GetMethodName, i);

                    UsageStats usageStats = new()
                    {
                        packageName = usageStat.Call<string>(PackageNameMethodName),
                        foregroundTime = usageStat.Call<long>(TotalTimeMethodName) / 1000,
                        firstTimeStamp = usageStat.Call<long>(FirstTimeStampMethodName),
                        lastTimeStamp = usageStat.Call<long>(LastTimeStampMethodName),
                        lastTimeUsed = usageStat.Call<long>(LastTimeUsedMethodName)
                    };

                    result.Add(usageStats);
                if (TyrLog.IsTraceEnabled)
                {
                    TyrLog.Debug(usageStats.ToString(), LogTag.Native);
                }
            }

        public DeviceData FetchDeviceData(AndroidJavaObject deviceDataNativeProvider)
        {
            DeviceData device = new();

            if (deviceDataNativeProvider == null)
            {
                TyrLog.Warning("No device data provider received from Android", LogTag.Native);
                return device;
            }

            try
            {
                // Common fields
                device.deviceId = deviceDataNativeProvider.Get<string>(nameof(device.deviceId));
                device.device = deviceDataNativeProvider.Get<string>(nameof(device.device));
                device.brand = deviceDataNativeProvider.Get<string>(nameof(device.brand));
                device.model = deviceDataNativeProvider.Get<string>(nameof(device.model));
                device.manufacturer = deviceDataNativeProvider.Get<string>(nameof(device.manufacturer));
                device.version = deviceDataNativeProvider.Get<string>(nameof(device.version));
                device.platform = Application.platform.ToString();
                device.sdkPlatform = TyrConstants.Common.SdkPlatformUnity;

                // Display info
                device.display = deviceDataNativeProvider.Get<string>(nameof(device.display));
                device.screenDensity = deviceDataNativeProvider.Get<string>(nameof(device.screenDensity));
                device.screenHeight = deviceDataNativeProvider.Get<string>(nameof(device.screenHeight));
                device.screenWidth = deviceDataNativeProvider.Get<string>(nameof(device.screenWidth));

                // Locale and time
                device.osLang = deviceDataNativeProvider.Get<string>(nameof(device.osLang));
                device.timeZone = deviceDataNativeProvider.Get<string>(nameof(device.timeZone));
                device.timeZoneOffset = deviceDataNativeProvider.Get<float>(nameof(device.timeZoneOffset));
                device.systemTime = deviceDataNativeProvider.Get<string>(nameof(device.systemTime));

                // Android-specific identifiers
                device.androidId = deviceDataNativeProvider.Get<string>(nameof(device.androidId));
                device.serialNumber = deviceDataNativeProvider.Get<string>(nameof(device.serialNumber));

                // Android-specific device info
                device.product = deviceDataNativeProvider.Get<string>(nameof(device.product));
                device.host = deviceDataNativeProvider.Get<string>(nameof(device.host));
                device.hardware = deviceDataNativeProvider.Get<string>(nameof(device.hardware));
                device.deviceAge = deviceDataNativeProvider.Get<string>(nameof(device.deviceAge));
                device.deviceBoard = deviceDataNativeProvider.Get<string>(nameof(device.deviceBoard));
                device.deviceBrand = deviceDataNativeProvider.Get<string>(nameof(device.deviceBrand));
                device.deviceFingerprint = deviceDataNativeProvider.Get<string>(nameof(device.deviceFingerprint));
                device.deviceHardware = deviceDataNativeProvider.Get<string>(nameof(device.deviceHardware));
                device.deviceManufacturer = deviceDataNativeProvider.Get<string>(nameof(device.deviceManufacturer));
                device.deviceModel = deviceDataNativeProvider.Get<string>(nameof(device.deviceModel));

                // Android OS and build info
                device.baseOs = deviceDataNativeProvider.Get<string>(nameof(device.baseOs));
                device.codename = deviceDataNativeProvider.Get<string>(nameof(device.codename));
                device.type = deviceDataNativeProvider.Get<string>(nameof(device.type));
                device.tags = deviceDataNativeProvider.Get<string>(nameof(device.tags));
                device.build = deviceDataNativeProvider.Get<string>(nameof(device.build));
                device.buildSign = deviceDataNativeProvider.Get<string>(nameof(device.buildSign));
                device.buildTags = deviceDataNativeProvider.Get<string>(nameof(device.buildTags));
                device.buildType = deviceDataNativeProvider.Get<string>(nameof(device.buildType));
                device.fingerprint = deviceDataNativeProvider.Get<string>(nameof(device.fingerprint));

                // Android version info
                device.androidVersion = deviceDataNativeProvider.Get<string>(nameof(device.androidVersion));
                device.androidSdkInt = deviceDataNativeProvider.Get<string>(nameof(device.androidSdkInt));
                device.apiVersion = TyrConstants.Sdk.ApiVersion;
                device.releaseVersion = deviceDataNativeProvider.Get<string>(nameof(device.releaseVersion));
                device.sdkVersion = TyrConstants.Sdk.SdkVersion;

                // Android app info
                device.package = deviceDataNativeProvider.Get<string>(PackageNameFieldName);
                device.installerPackageName = deviceDataNativeProvider.Get<string>(nameof(device.installerPackageName));
                device.installerStore = deviceDataNativeProvider.Get<string>(nameof(device.installerStore));

                // Android device status
                device.rooted = deviceDataNativeProvider.Get<bool>(nameof(device.rooted));
                device.@virtual = deviceDataNativeProvider.Get<bool>(VirtualFieldName);
                device.isVpnActive = deviceDataNativeProvider.Get<bool>(nameof(device.isVpnActive));

                // Android network info
                device.carrierName = deviceDataNativeProvider.Get<string>(nameof(device.carrierName));
                device.connectionType = deviceDataNativeProvider.Get<string>(nameof(device.connectionType));
                device.isRoaming = deviceDataNativeProvider.Get<string>(nameof(device.isRoaming));
                device.phoneType = deviceDataNativeProvider.Get<string>(nameof(device.phoneType));
                device.simOperator = deviceDataNativeProvider.Get<string>(nameof(device.simOperator));
                device.simOperatorName = deviceDataNativeProvider.Get<string>(nameof(device.simOperatorName));
                device.simCountryIso = deviceDataNativeProvider.Get<string>(nameof(device.simCountryIso));
                device.countryIso = deviceDataNativeProvider.Get<string>(nameof(device.countryIso));
                device.mcc = deviceDataNativeProvider.Get<string>(nameof(device.mcc));
                device.mnc = deviceDataNativeProvider.Get<string>(nameof(device.mnc));
                device.mccMnc = deviceDataNativeProvider.Get<string>(nameof(device.mccMnc));
                device.networkSpeed = deviceDataNativeProvider.Get<string>(nameof(device.networkSpeed));

                // Android CPU info
                device.cpuCores = deviceDataNativeProvider.Get<string>(nameof(device.cpuCores));
                device.cpuHardware = deviceDataNativeProvider.Get<string>(nameof(device.cpuHardware));
                device.cpuModel = deviceDataNativeProvider.Get<string>(nameof(device.cpuModel));
                device.cpuType = deviceDataNativeProvider.Get<string>(nameof(device.cpuType));
                device.osArch = deviceDataNativeProvider.Get<string>(nameof(device.osArch));
                device.supportedAbis = deviceDataNativeProvider.Get<string>(nameof(device.supportedAbis));
                device.supported32BitAbis = deviceDataNativeProvider.Get<string>(nameof(device.supported32BitAbis));
                device.supported64BitAbis = deviceDataNativeProvider.Get<string>(nameof(device.supported64BitAbis));

                // Android memory info
                device.totalMemory = deviceDataNativeProvider.Get<string>(nameof(device.totalMemory));
                device.freeMemory = deviceDataNativeProvider.Get<string>(nameof(device.freeMemory));
                device.maxMemory = deviceDataNativeProvider.Get<string>(nameof(device.maxMemory));

                // Android time info
                device.deviceBootTime = deviceDataNativeProvider.Get<string>(nameof(device.deviceBootTime));
                device.deviceUpTime = deviceDataNativeProvider.Get<string>(nameof(device.deviceUpTime));
                
                device.googleAppSetId = deviceDataNativeProvider.Get<string>(nameof(device.googleAppSetId));
                device.gpu = SystemInfo.graphicsDeviceName;
                device.bluetooth = deviceDataNativeProvider.Get<string>(nameof(device.bluetooth));
                device.touchSupport = deviceDataNativeProvider.Get<string>(nameof(device.touchSupport));

                TyrLog.Debug("Successfully fetched device data from Android", LogTag.Native);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Error fetching device data from Android: {ex.Message}", ex, LogTag.Native);
            }

            return device;
        }
    }
}

#endif
