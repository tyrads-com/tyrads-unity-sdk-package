using System.Globalization;
using TyrAds.Data;

namespace TyrAds.Internal.Utility
{
    internal static class OsLanguageUtility
    {
        public static string GetOsLanguageTag()
        {
            string cultureName = CultureInfo.CurrentUICulture.Name;

            string osLanguageTag = string.IsNullOrEmpty(cultureName)
                ? LanguageCode.GetLanguageCodeBasedSystemLanguage()
                : cultureName;

            return osLanguageTag;
        }
    }
}
