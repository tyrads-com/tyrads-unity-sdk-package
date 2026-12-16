namespace TyrAds.Internal.Infrastructure.Services.StaticData
{
    internal static class AssetsPath
    {
        public const string AssetsBasePath = "TyrAds/";
        public const string TyrSdkPluginPath = AssetsBasePath + "Prefabs/TyrSDKPlugin";
        public const string LocalizationPath = AssetsBasePath + "Localization/";
        public const string TranslationsFallbackPath = LocalizationPath + "Translations";
        public const string TranslationsMetadataFallbackPath = LocalizationPath + "TranslationsMetadata";

        public const string SettingsFileName = "tyrsdk-settings";
        public const string TyrSdkSettingsPath = AssetsBasePath + SettingsFileName;
        public const string TyrSDKSessionFileNameTemplate = "tyr_sdk_settings_v{0}" + JsonFileExtension;
        public const string JsonFileExtension = ".json";
        public const string AssetFileExtension = ".asset";

        public const string InitializationWizardPath = AssetsBasePath + "Prefabs/InitializationWizard";
    }
}
