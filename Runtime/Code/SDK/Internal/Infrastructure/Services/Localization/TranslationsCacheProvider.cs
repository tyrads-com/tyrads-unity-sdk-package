using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.Localization
{
    internal sealed class TranslationsCacheProvider : ITranslationsCacheProvider
    {
        private const string JsonSearchPattern = "*" + AssetsPath.JsonFileExtension;
        private const string TranslationVersionSearchPattern = "TranslationsVersion" + AssetsPath.JsonFileExtension;

        private static readonly string _translationsDirectory = Path.Combine(
            Application.persistentDataPath,
            "Translations");
        private static readonly string _cachedTranslationsMetadataPath = Path.Combine(
            Application.persistentDataPath,
            TranslationVersionSearchPattern);

        private readonly Dictionary<string, TyrResponse<TranslationRecord[]>> _cachedTranslations = new();
        private readonly Dictionary<string, TranslationVersion> _cachedTranslationsMetadata = new();

        private CancellationTokenSource _metadataCts;

        public IReadOnlyDictionary<string, TyrResponse<TranslationRecord[]>> CachedTranslations => _cachedTranslations;

        public TranslationsCacheProvider()
        {
            if (!Directory.Exists(_translationsDirectory))
            {
                Directory.CreateDirectory(_translationsDirectory);
            }

            LoadCachedTranslationsMetadata();
            LoadAllCachedTranslations();
        }

        public bool IsTranslationShouldBeUpdated(TranslationVersion translationVersion)
        {
            bool hasTranslationCache = _cachedTranslations.ContainsKey(translationVersion.code);

            if (_cachedTranslationsMetadata.TryGetValue(
                    translationVersion.code,
                    out TranslationVersion cachedTranslationVersion) &&
                hasTranslationCache)
            {
                return cachedTranslationVersion.sha256 != translationVersion.sha256;
            }

            return true;
        }

        public void SaveTranslation(
            string languageCode,
            TyrResponse<TranslationRecord[]> languageContent,
            CancellationToken cancellationToken)
        {
            string path = GetDataPath(languageCode);
            string json = JsonUtility.ToJson(languageContent);
            _cachedTranslations[languageCode] = languageContent;
            File.WriteAllTextAsync(path, json, cancellationToken).Forget();
        }

        public void SaveTranslationsMetadata(TyrResponse<TranslationVersion[]> metadata)
        {
            CancellationTokenSourceUtility.ReleaseAndRenew(ref _metadataCts);
            _cachedTranslationsMetadata.Clear();

            if (metadata?.data == null)
            {
                metadata = new TyrResponse<TranslationVersion[]>
                {
                    data = Array.Empty<TranslationVersion>(),
                    message = string.Empty,
                };
            }

            foreach (TranslationVersion version in metadata.data)
            {
                _cachedTranslationsMetadata.Add(version.code, version);
            }

            string json = JsonUtility.ToJson(metadata);
            File.WriteAllTextAsync(_cachedTranslationsMetadataPath, json, _metadataCts.Token).Forget();
        }

        private void LoadCachedTranslationsMetadata()
        {
            if (!File.Exists(_cachedTranslationsMetadataPath))
            {
                LoadFallbackCachedMetadata();

                return;
            }

            try
            {
                string json = File.ReadAllText(_cachedTranslationsMetadataPath);

                TyrResponse<TranslationVersion[]> cache =
                    JsonConverter.FromJson<TyrResponse<TranslationVersion[]>>(json);

                SaveTranslationsMetadata(cache);
            }
            catch (Exception)
            {
                LoadFallbackCachedMetadata();
            }
        }

        private void LoadFallbackCachedMetadata()
        {
            TyrResponse<TranslationVersion[]> metadata = null;

            try
            {
                TextAsset jsonAsset = Resources.Load<TextAsset>(AssetsPath.TranslationsMetadataFallbackPath);
                string json = jsonAsset.text;
                metadata = JsonConverter.FromJson<TyrResponse<TranslationVersion[]>>(json);
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Failed to load fallback metadata {ex.Message}", ex, LogTag.Storage);
            }
            finally
            {
                SaveTranslationsMetadata(metadata);
            }
        }

        private void LoadAllCachedTranslations()
        {
            string[] fileNames = Directory.GetFiles(
                _translationsDirectory,
                JsonSearchPattern,
                SearchOption.TopDirectoryOnly);

            foreach (string fileName in fileNames)
            {
                string languageCode = Path.GetFileNameWithoutExtension(fileName);
                string json = File.ReadAllText(fileName);

                TyrResponse<TranslationRecord[]> languageContent =
                    JsonConverter.FromJson<TyrResponse<TranslationRecord[]>>(json);

                _cachedTranslations[languageCode] = languageContent;
            }

            if (CachedTranslations.Count <= 0)
            {
                LoadBuildInFiles();
            }
        }

        private void LoadBuildInFiles()
        {
            TextAsset[] fallbacksFiles = Resources.LoadAll<TextAsset>(AssetsPath.TranslationsFallbackPath);

            foreach (TextAsset jsonAsset in fallbacksFiles)
            {
                string json = jsonAsset.text;
                string languageCode = Path.GetFileNameWithoutExtension(jsonAsset.name);

                TyrResponse<TranslationRecord[]> languageContent =
                    JsonConverter.FromJson<TyrResponse<TranslationRecord[]>>(json);

                SaveTranslation(languageCode, languageContent, CancellationToken.None);
            }
        }

        private static string GetDataPath(string lang)
        {
            return Path.Combine(_translationsDirectory, $"{lang}{AssetsPath.JsonFileExtension}");
        }
    }
}
