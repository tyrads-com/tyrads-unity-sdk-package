using System.Collections.Generic;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.MMP.Mappers
{
    internal static class AppsFlyerAttributionMapper
    {
        public static TyradsMediaSourceInfo Map(IDictionary<string, object> data)
        {
            if (data == null || data.Count == 0)
            {
                return null;
            }

            string mediaSource = GetString(data, "media_source");

            if (string.IsNullOrEmpty(mediaSource))
            {
                return null;
            }

            string subSource = GetString(data, "af_siteid") ??
                GetString(data, "site_id") ?? GetString(data, "af_channel");

            string adsetName = GetString(data, "af_adset") ?? GetString(data, "adset");

            bool? incentivized = GetBool(data, "is_incentivized") ?? GetBool(data, "is_paid");

            return new TyradsMediaSourceInfo(
                mediaSource,
                GetString(data, "campaign"),
                GetString(data, "campaign_id"),
                subSource,
                incentivized,
                adsetName,
                GetString(data, "adset_id"),
                GetString(data, "af_ad"),
                GetString(data, "ad_id"),
                GetString(data, "af_sub1"),
                GetString(data, "af_sub2"),
                GetString(data, "af_sub3"),
                GetString(data, "af_sub4"),
                GetString(data, "af_sub5"));
        }

        private static string GetString(IDictionary<string, object> data, string key)
        {
            if (!data.TryGetValue(key, out object value) || value == null)
            {
                return null;
            }

            string str = value.ToString();
            return string.IsNullOrEmpty(str) ? null : str;
        }

        private static bool? GetBool(IDictionary<string, object> data, string key)
        {
            if (!data.TryGetValue(key, out object value) || value == null)
            {
                return null;
            }

            if (value is bool b)
            {
                return b;
            }

            if (value is string s && bool.TryParse(s, out bool parsed))
            {
                return parsed;
            }

            return null;
        }
    }
}
