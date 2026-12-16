using System;
using System.Collections.Generic;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.MMP.Mappers
{
    internal static class AdjustAttributionMapper
    {
        public static TyradsMediaSourceInfo Map(IDictionary<string, object> data)
        {
            if (data == null || data.Count == 0)
            {
                return null;
            }

            string network = GetString(data, "network");

            if (string.IsNullOrEmpty(network))
            {
                return null;
            }

            if (string.Equals(network, "Organic", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string publisherId = GetString(data, "publisher_id");
            string sourceId = GetString(data, "source_id");
            string subSource = BuildComposite(publisherId, sourceId) ?? GetString(data, "click_label");

            string campaignId = GetString(data, "campaign_id") ?? GetString(data, "tracker_token");

            return new TyradsMediaSourceInfo(
                network,
                GetString(data, "campaign"),
                campaignId,
                subSource,
                null,
                GetString(data, "adgroup"),
                null,
                GetString(data, "creative"),
                GetString(data, "creative_id"),
                GetString(data, "tracker_name"));
        }

        private static string BuildComposite(string publisherId, string sourceId)
        {
            if (string.IsNullOrEmpty(publisherId) || string.IsNullOrEmpty(sourceId))
            {
                return null;
            }

            return $"{publisherId}_{sourceId}";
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
    }
}
