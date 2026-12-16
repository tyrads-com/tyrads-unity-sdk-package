using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Settings;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal class LocalizationProvider : ILocalizationProvider
    {
        public event Action LanguageChanged;

        private readonly Dictionary<string, Dictionary<string, string>> _allLocalizations = new();
        private readonly ITranslationsCacheProvider _translationsCacheProvider;
        private readonly ITranslationsUpdateService _translationsUpdateService;
        private readonly IStaticDataService _staticDataService;

        public string CurrentLanguage { get; private set; } = LanguageCode.English;

        public LocalizationProvider(
            IStaticDataService staticDataService,
            ITranslationsCacheProvider translationsCacheProvider,
            ITranslationsUpdateService translationsUpdateService)
        {
            _staticDataService = staticDataService;
            _translationsCacheProvider = translationsCacheProvider;
            _translationsUpdateService = translationsUpdateService;

            DefineCachedLocalization();
            DefineDefaultLanguage();
            SetLanguage(CurrentLanguage);

            _translationsUpdateService.LanguageContentRefreshed += OnLanguageContentRefreshed;
        }

        public void Dispose()
        {
            _translationsUpdateService.LanguageContentRefreshed -= OnLanguageContentRefreshed;
        }

        public void RefreshTranslations(SessionData sessionData)
        {
            _translationsUpdateService.TryUpdateTranslationAsync(CurrentLanguage, sessionData, CancellationToken.None)
                .Forget();
        }

        public void SetLanguage(string language)
        {
            _staticDataService.Language = language;
            CurrentLanguage = language;
            TyrLog.Info($"Change language to {language}", LogTag.Core);
            LanguageChanged.TryToCall();
        }

        public string GetLocalizedText(string key)
        {
            if (_allLocalizations.TryGetValue(CurrentLanguage, out Dictionary<string, string> localizations))
            {
                if (localizations.TryGetValue(key, out string localizedText))
                {
                    return localizedText;
                }
            }

            if (_allLocalizations.TryGetValue(LanguageCode.English, out localizations) &&
                localizations.TryGetValue(key, out string enLocalizedText))
            {
                return enLocalizedText;
            }

            return key;
        }

        private void DefineDefaultLanguage()
        {
            CurrentLanguage = string.IsNullOrEmpty(_staticDataService.Language)
                ? LanguageCode.GetLanguageCodeBasedSystemLanguage()
                : _staticDataService.Language;
        }

        private void DefineCachedLocalization()
        {
            IReadOnlyDictionary<string, TyrResponse<TranslationRecord[]>> cachedLocalizations =
                _translationsCacheProvider.CachedTranslations;

            foreach (KeyValuePair<string, TyrResponse<TranslationRecord[]>> localization in cachedLocalizations)
            {
                Dictionary<string, string> localizationMap = localization.Value.data
                    .ToDictionary(item => item.key[0], item => item.value);

                _allLocalizations.Add(localization.Key, localizationMap);
            }
        }

        private void OnLanguageContentRefreshed(string languageCode)
        {
            if (_translationsCacheProvider.CachedTranslations.TryGetValue(
                    languageCode,
                    out TyrResponse<TranslationRecord[]> cachedLanguageContent))
            {
                _allLocalizations[languageCode] = cachedLanguageContent.data
                    .ToDictionary(item => item.key[0], item => item.value);
            }

            if (languageCode == CurrentLanguage)
            {
                LanguageChanged.TryToCall();
            }
        }
    }
}
