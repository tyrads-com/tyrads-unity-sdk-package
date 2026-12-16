using TyrAds.Data;
using UnityEngine;

namespace TyrAds.Internal.Settings
{
    internal class SessionData
    {
        public readonly SessionConfig SessionConfig;
        public readonly string ApiToken;
        public readonly Color? PremiumColor;
        public readonly Color? MainColor;

        public string ApiKey => SessionConfig.ApiKey;
        public string ApiSecret => SessionConfig.ApiSecret;
        public string EncryptionKey => SessionConfig.EncryptionKey;

        public SessionData()
        {
            SessionConfig = new SessionConfig();
            ApiToken = string.Empty;
            PremiumColor = null;
            MainColor = null;
        }

        public SessionData(
            SessionConfig sessionConfig,
            string apiToken,
            string premiumColorHex,
            string mainColorHex)
        {
            SessionConfig = sessionConfig;
            ApiToken = apiToken;

            if (ColorUtility.TryParseHtmlString(premiumColorHex, out Color premiumColor))
            {
                PremiumColor = premiumColor;
            }

            if (ColorUtility.TryParseHtmlString(mainColorHex, out Color mainColor))
            {
                MainColor = mainColor;
            }
        }

        public bool IsInitialized()
        {
            return SessionConfig.IsValid() && !string.IsNullOrEmpty(ApiToken);
        }
    }
}
