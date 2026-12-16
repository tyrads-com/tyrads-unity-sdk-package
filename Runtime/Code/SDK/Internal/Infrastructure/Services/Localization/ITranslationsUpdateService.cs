using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Settings;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal interface ITranslationsUpdateService
    {
        event Action<string> LanguageContentRefreshed;

        Task TryUpdateTranslationAsync(
            string selectedLanguageCode,
            SessionData sessionData,
            CancellationToken cancellationToken);
    }
}
