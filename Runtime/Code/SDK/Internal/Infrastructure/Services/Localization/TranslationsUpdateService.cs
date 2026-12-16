using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Settings;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal sealed class TranslationsUpdateService : ITranslationsUpdateService
    {
        public event Action<string> LanguageContentRefreshed;

        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly IEnvironmentService _environmentService;
        private readonly ITranslationsCacheProvider _translationsCacheProvider;

        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public TranslationsUpdateService(
            ITranslationsCacheProvider translationsCacheProvider,
            IEnvironmentService environmentService,
            IApiHeadersProvider apiHeadersProvider)
        {
            _translationsCacheProvider = translationsCacheProvider;
            _environmentService = environmentService;
            _apiHeadersProvider = apiHeadersProvider;
        }

        public async Task TryUpdateTranslationAsync(
            string selectedLanguageCode,
            SessionData sessionData,
            CancellationToken cancellationToken)
        {
            Dictionary<string, string> headers = _apiHeadersProvider.GetDefaultApiHeaders(sessionData.SessionConfig);
            TranslationsVersionRequest request = new(headers);

            ResponseResult<TyrResponse<TranslationVersion[]>> result =
                await CommunicationService
                    .SendMessageAsync<TranslationsVersionRequest, TyrResponse<TranslationVersion[]>>(
                        request,
                        false,
                        CancellationToken.None);

            if (result.StatusCode != ResponseStatusCode.Success)
            {
                TyrLog.Error($"Failed to download translation with code {selectedLanguageCode}", LogTag.Storage);
                return;
            }

            List<TranslationVersion> translationsVersion = result.Response.data
                .Where(_translationsCacheProvider.IsTranslationShouldBeUpdated).ToList();

            await FetchLanguagesOnBackgroundAsync(
                selectedLanguageCode,
                translationsVersion,
                sessionData,
                cancellationToken);

            _translationsCacheProvider.SaveTranslationsMetadata(result.Response);
        }

        private async Task LoadLanguageContentInBackgroundAsync(
            string languageCode,
            SessionData sessionData,
            CancellationToken cancellationToken)
        {
            Dictionary<string, string> headers = _apiHeadersProvider.GetDefaultApiHeaders(sessionData.SessionConfig);
            TranslationRequest request = new(languageCode, headers);

            ResponseResult<TyrResponse<TranslationRecord[]>> result =
                await CommunicationService.SendMessageAsync<TranslationRequest, TyrResponse<TranslationRecord[]>>(
                    request,
                    false,
                    CancellationToken.None);

            if (result.StatusCode != ResponseStatusCode.Success)
            {
                TyrLog.Error($"Failed to download translation with code {languageCode}", LogTag.Storage);
                return;
            }

            _translationsCacheProvider.SaveTranslation(languageCode, result.Response, cancellationToken);
            LanguageContentRefreshed.TryToCall(languageCode);
        }

        private async Task FetchLanguagesOnBackgroundAsync(
            string selectedLanguageCode,
            List<TranslationVersion> modifiedTranslations,
            SessionData sessionData,
            CancellationToken cancellationToken)
        {
            if (modifiedTranslations.Exists(item => item.code == selectedLanguageCode))
            {
                await LoadLanguageContentInBackgroundAsync(selectedLanguageCode, sessionData, cancellationToken);
            }

            List<Task> languageUploadTasks = new();

            foreach (TranslationVersion translationVersion in modifiedTranslations)
            {
                if (translationVersion.code == selectedLanguageCode)
                {
                    continue;
                }

                Task loadLanguageTask = LoadLanguageContentInBackgroundAsync(
                    translationVersion.code,
                    sessionData,
                    cancellationToken);

                languageUploadTasks.Add(loadLanguageTask);
            }

            await Task.WhenAll(languageUploadTasks.ToArray());
        }
    }
}
