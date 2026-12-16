// ReSharper disable UnusedMember.Global

namespace TyrAds.Internal
{
    internal static class TyrConstants
    {
        internal static class Sdk
        {
            public const string ApiVersion = "4.0";
            public const string SdkVersion = "4.0.6";
        }

        internal static class Common
        {
            public const int MillisecondsInSecond = 1000;
            public const string PlatformAndroid = "Android";
            public const string PlatformIOS = "iOS";
            public const string PlatformWeb = "Web";
            public const string ErrorPrefix = "ERROR:";
            public const string SdkPlatformUnity = "Unity";
            public const string EmptyJson = "{}";
            public const float AdvertisingIdFetchTimeout = 5f;
            public const float PlayIntegrityFetchTimeout = 15f;
            public const int RetryMaxAttempts = 3;
            public const float RetryDelaySeconds = 2f;
            public const int MediaSourceResolveTimeoutMs = 3000;
        }

        internal static class TrackingEvents
        {
            public const string Initialized = "Initialized";
            public const string ProfileUpdated = "ProfileUpdated";
            public const string UsageDataGranted = "UsageDataGranted";
            public const string Opened = "Opened";
            public const string CampaignActivated = "CampaignActivated";
            public const string Closed = "Closed";
            public const string PremiumCampaignShown = "PremiumCampaignShown";
            public const string PremiumCampaignClicked = "PremiumCampaignClicked";
        }
    }
}
