using System;
using System.Collections.Generic;
using System.Globalization;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.JsonSerializer;

namespace TyrAds.Internal.Infrastructure.Logger
{
    /// <summary>One log line received from the native plugin.</summary>
    internal readonly struct NativeLogPayload
    {
        public TyrLogLevels Level { get; }
        public string Tag { get; }
        public string Message { get; }
        public DateTime TimestampUtc { get; }

        public NativeLogPayload(
            TyrLogLevels level,
            string tag,
            string message,
            DateTime timestampUtc)
        {
            Level = level;
            Tag = tag ?? string.Empty;
            Message = message ?? string.Empty;
            TimestampUtc = timestampUtc;
        }
    }

    /// <summary>
    /// Parses native log lines. The Android and iOS plugins send a JSON object:
    /// <c>{"level":"warning","tag":"WebView","message":"...","timestampUtc":"2026-11-18T10:00:00.000Z"}</c>.
    /// The JSON is read with the SDK's own parser and no registered converter, because native lines can arrive before
    /// the bootstrapper registers converters.
    /// </summary>
    internal static class NativeLogParser
    {
        private const string LevelKey = "level";
        private const string TagKey = "tag";
        private const string MessageKey = "message";
        private const string TimestampKey = "timestampUtc";

        public static bool TryParse(string json, out NativeLogPayload result)
        {
            result = default;
            Dictionary<string, object> root;

            try
            {
                root = Json.Deserialize(json) as Dictionary<string, object>;
            }
            catch (Exception)
            {
                return false;
            }

            if (root == null)
            {
                return false;
            }

            string message = GetString(root, MessageKey);

            if (string.IsNullOrEmpty(message))
            {
                return false;
            }

            TyrLogLevels level = LogLevelMapper.FromName(GetString(root, LevelKey));
            string tag = GetString(root, TagKey);
            DateTime timestampUtc = ParseTimestamp(GetString(root, TimestampKey));
            result = new NativeLogPayload(level, tag, message, timestampUtc);

            return true;
        }

        private static DateTime ParseTimestamp(string value)
        {
            const DateTimeStyles styles = DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal;

            return !string.IsNullOrEmpty(value) &&
                DateTime.TryParse(value, CultureInfo.InvariantCulture, styles, out DateTime parsed)
                    ? parsed
                    : DateTime.UtcNow;
        }

        private static string GetString(Dictionary<string, object> root, string key)
        {
            return root.TryGetValue(key, out object value) ? value as string : null;
        }
    }
}
