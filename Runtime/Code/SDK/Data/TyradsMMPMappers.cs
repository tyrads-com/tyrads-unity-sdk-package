using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Services.MMP.Mappers;

namespace TyrAds.Data
{
    /// <summary>
    /// Converts a Mobile Measurement Partner (MMP) attribution payload into a
    /// <see cref="TyradsMediaSourceInfo" />. Pass the result to
    /// TyrSDKPlugin.Instance.SetMediaSourceInfo before calling LoginUserAsync.
    /// </summary>
    public static class TyradsMMPMappers
    {
        /// <summary>
        /// Maps already-parsed AppsFlyer conversion data. Returns null for organic or empty data.
        /// </summary>
        public static TyradsMediaSourceInfo FromAppsFlyer(IDictionary<string, object> data)
        {
            return AppsFlyerAttributionMapper.Map(data);
        }

        /// <summary>
        /// Maps the raw AppsFlyer conversion-data JSON delivered to onConversionDataSuccess.
        /// Returns null for organic, empty, or unparseable input.
        /// </summary>
        public static TyradsMediaSourceInfo FromAppsFlyer(string conversionDataJson)
        {
            if (string.IsNullOrEmpty(conversionDataJson))
            {
                return null;
            }

            if (Json.Deserialize(conversionDataJson) is not Dictionary<string, object> dict)
            {
                return null;
            }

            return AppsFlyerAttributionMapper.Map(dict);
        }

        /// <summary>
        /// Maps Adjust attribution fields. Returns null when the network is organic or missing.
        /// </summary>
        public static TyradsMediaSourceInfo FromAdjust(IDictionary<string, object> data)
        {
            return AdjustAttributionMapper.Map(data);
        }
    }
}
