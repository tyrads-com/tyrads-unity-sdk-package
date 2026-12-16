using System;

namespace TyrAds.Internal.Infrastructure.Environment
{
    internal readonly struct EnvironmentConfig : IEquatable<EnvironmentConfig>
    {
        public readonly EnvironmentType EnvironmentType;
        public readonly string ApiUri;
        public readonly string ApiVersion;
        public readonly string OffersUri;
        public readonly string OffersVersion;
        public readonly uint RequestsDefaultTimeoutMs;

        public static readonly EnvironmentConfig DefaultConfig = new(
            EnvironmentType.Production,
            "https://api.tyrads.com",
            TyrConstants.Sdk.ApiVersion,
            "https://sdk.tyrads.com",
            "4");

        public string BaseApiUri => $"{ApiUri}/v{ApiVersion}/";

        public EnvironmentConfig(
            EnvironmentType environmentType,
            string apiUri,
            string apiVersion,
            string offersUri,
            string offersVersion,
            uint requestsDefaultTimeoutMs = 0)
        {
            EnvironmentType = environmentType;
            ApiUri = apiUri;
            ApiVersion = apiVersion;
            OffersUri = offersUri;
            OffersVersion = offersVersion;
            RequestsDefaultTimeoutMs = requestsDefaultTimeoutMs;
        }

        public bool Equals(EnvironmentConfig other)
        {
            return EnvironmentType == other.EnvironmentType &&
                ApiUri == other.ApiUri &&
                ApiVersion == other.ApiVersion &&
                OffersUri == other.OffersUri &&
                OffersVersion == other.OffersVersion &&
                RequestsDefaultTimeoutMs == other.RequestsDefaultTimeoutMs;
        }

        public override bool Equals(object obj)
        {
            return obj is EnvironmentConfig other && Equals(other);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(
                (int)EnvironmentType,
                ApiUri,
                ApiVersion,
                OffersUri,
                OffersVersion,
                RequestsDefaultTimeoutMs);
        }
    }
}
