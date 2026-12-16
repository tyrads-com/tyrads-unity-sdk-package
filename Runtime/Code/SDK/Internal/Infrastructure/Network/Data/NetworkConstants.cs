namespace TyrAds.Internal.Infrastructure.Network.Data
{
    internal static class NetworkConstants
    {
        public const string DocumentationUrl = "https://techdoc.tyrads.com/s/tyrsdk/welcome";
        public const string TyrAdsHomepageUrl = "https://tyrads.com";
        public const string PrivacyPolicy = "https://tyrads.com/tyrsdk-privacy-policy/";
        public const string TermsOfService = "https://tyrads.com/tyrsdk-terms-of-service/";

        public const string UserIdHeader = "X-User-ID";
        public const string ApiKeyHeader = "X-API-Key";
        public const string ApiSecretHeader = "X-API-Secret";
        public const string SDKPlatformHeader = "X-SDK-Platform";
        public const string SDKVersionHeader = "X-SDK-Version";
        public const string SecureModeHeader = "X-Secure-Mode";
        public const string PlayIntegrityHeader = "X-Play-Integrity";
        public const string APITokenHeader = "X-Api-Token";
        public const string ContentTypeHeader = "Content-Type";
        public const string JsonContentTypeValue = "application/json";

        public const string SecureBasicMode = "BASIC";
        public const string SecurePlainMode = "PLAIN";

        public const uint BuildInDefaultTimeoutMilliSeconds = 30000;
    }
}
