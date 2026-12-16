using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization
{
    [Serializable]
    internal class DeviceData
    {
        // Common fields across platforms
        public string deviceId;
        public string device;
        public string brand;
        public string model;
        public string manufacturer;
        public string version;
        public string platform;
        public string sdkPlatform;
        // Display info
        public string display;
        public string screenDensity;
        public string screenHeight;
        public string screenWidth;
        public string osLang;
        public string timeZone;
        public float timeZoneOffset;
        public string systemTime;
        public string androidId;
        public string serialNumber;
        public string product;
        public string host;
        public string hardware;
        public string deviceAge;
        public string deviceBoard;
        public string deviceBrand;
        public string deviceFingerprint;
        public string deviceHardware;
        public string deviceManufacturer;
        public string deviceModel;
        public string baseOs;
        public string codename;
        public string type;
        public string tags;
        public string build;
        public string buildSign;
        public string buildTags;
        public string buildType;
        public string fingerprint;
        public string androidVersion;
        public string androidSdkInt;
        public string apiVersion;
        public string releaseVersion;
        public string sdkVersion;
        public string package;
        public string installerPackageName;
        public string installerStore;
        public bool rooted;
        public bool @virtual;
        public bool isVpnActive;
        public string carrierName;
        public string connectionType;
        public string isRoaming;
        public string phoneType;
        public string simOperator;
        public string simOperatorName;
        public string simCountryIso;
        public string countryIso;
        public string mcc;
        public string mnc;
        public string mccMnc;
        public string networkSpeed;
        public string cpuCores;
        public string cpuHardware;
        public string cpuModel;
        public string cpuType;
        public string osArch;
        public string supportedAbis;
        public string supported32BitAbis;
        public string supported64BitAbis;
        public string totalMemory;
        public string freeMemory;
        public string maxMemory;
        public string deviceBootTime;
        public string deviceUpTime;
        public string identifierForVendor;
        public string deviceName;
        public string modelName;
        public string googleAppSetId;
        public string gpu;
        public string bluetooth;
        public string touchSupport;
    }
}
