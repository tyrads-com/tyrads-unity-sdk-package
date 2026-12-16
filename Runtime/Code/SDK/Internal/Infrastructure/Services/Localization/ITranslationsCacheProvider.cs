using System.Collections.Generic;
using System.Threading;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal interface ITranslationsCacheProvider
    {
        IReadOnlyDictionary<string, TyrResponse<TranslationRecord[]>> CachedTranslations { get; }
        bool IsTranslationShouldBeUpdated(TranslationVersion translationVersion);

        void SaveTranslation(
            string languageCode,
            TyrResponse<TranslationRecord[]> languageContent,
            CancellationToken cancellationToken);

        void SaveTranslationsMetadata(TyrResponse<TranslationVersion[]> metadata);
    }
}
