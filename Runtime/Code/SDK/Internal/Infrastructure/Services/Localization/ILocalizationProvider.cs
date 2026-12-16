using System;
using TyrAds.Internal.Settings;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal interface ILocalizationProvider : IService
    {
        event Action LanguageChanged;

        string CurrentLanguage { get; }

        void SetLanguage(string language);
        string GetLocalizedText(string key);
        void RefreshTranslations(SessionData sessionId);
    }
}
