using System;
using System.Globalization;

namespace TyrAds.Internal.Utility
{
    internal static class DateTimeUtils
    {
        private const string TyrDateFormat = "yyyy-MM-ddTHH:mm:ssZ";

        public static string ToTyrDateString(this DateTime date)
        {
            return date.ToString(TyrDateFormat, CultureInfo.InvariantCulture);
        }

        public static bool TryParseTyrDate(string value, out DateTime utc)
        {
            utc = default;

            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            if (!DateTimeOffset.TryParseExact(
                    value,
                    TyrDateFormat,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                    out DateTimeOffset dto))
            {
                return false;
            }

            utc = dto.UtcDateTime;
            return true;
        }

        public static string To_HH_mm_ss(this TimeSpan time)
        {
            if (time < TimeSpan.Zero)
            {
                time = TimeSpan.Zero;
            }

            return $"{(int)time.TotalHours:D2}:{time.Minutes:D2}:{time.Seconds:D2}";
        }
    }
}
