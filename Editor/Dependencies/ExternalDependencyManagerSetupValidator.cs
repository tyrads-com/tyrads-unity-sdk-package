using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using UnityEngine;

namespace TyrAds.Editor.Dependencies
{
    /// <summary>
    /// The SDK's Android libraries come from its TyrAdsSDK.androidlib Gradle subproject, and EDM4U adds the
    /// same Maven libraries when it is installed. Gradle merges the two only when EDM4U writes into the Custom Main
    /// Gradle Template. Otherwise EDM4U copies .aar files into Assets/Plugins/Android, which Gradle cannot match
    /// to Maven libraries, and the build fails with "Duplicate class" errors.
    /// </summary>
    internal static class ExternalDependencyManagerSetupValidator
    {
        private const string MainGradleTemplatePath = "Assets/Plugins/Android/mainTemplate.gradle";
        private const string ResolverSettingsPath = "ProjectSettings/GvhProjectSettings.xml";
        private const string ProjectSettingElement = "projectSetting";
        private const string NameAttribute = "name";
        private const string ValueAttribute = "value";
        private const string PatchMainTemplateSettingName = "GooglePlayServices.PatchMainTemplateGradle";

        public static bool HasCopyModeConflict(out string warning)
        {
            warning = null;

            if (!ExternalDependencyManagerDetector.IsInstalled())
            {
                return false;
            }

            bool hasMainTemplate = File.Exists(MainGradleTemplatePath);
            bool isPatchingDisabled = IsMainTemplatePatchingDisabled(ReadResolverSettings());

            if (hasMainTemplate && !isPatchingDisabled)
            {
                return false;
            }

            warning = BuildWarningMessage(hasMainTemplate);

            return true;
        }

        /// <summary>
        /// Reads EDM4U's "Patch mainTemplate.gradle" setting. It is on by default, so a missing setting means enabled.
        /// </summary>
        public static bool IsMainTemplatePatchingDisabled(string resolverSettingsXml)
        {
            if (string.IsNullOrWhiteSpace(resolverSettingsXml))
            {
                return false;
            }

            try
            {
                XElement setting = XDocument.Parse(resolverSettingsXml)
                    .Descendants(ProjectSettingElement)
                    .FirstOrDefault(element =>
                        (string)element.Attribute(NameAttribute) == PatchMainTemplateSettingName);

                string value = (string)setting?.Attribute(ValueAttribute);

                return string.Equals(value, bool.FalseString, StringComparison.OrdinalIgnoreCase);
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static string ReadResolverSettings()
        {
            try
            {
                return File.Exists(ResolverSettingsPath) ? File.ReadAllText(ResolverSettingsPath) : null;
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[TyrAds] Unable to read {ResolverSettingsPath}: {exception.Message}");

                return null;
            }
        }

        private static string BuildWarningMessage(bool hasMainTemplate)
        {
            string fix = hasMainTemplate
                ? "Enable \"Patch mainTemplate.gradle\" in Assets > External Dependency Manager > Android Resolver > Settings"
                : "Enable Custom Main Gradle Template in Project Settings > Player > Android > Publishing Settings";

            return
                "[TyrAds] External Dependency Manager for Unity (EDM4U) is set to copy Android libraries into Assets/Plugins/Android. " +
                "The TyrAds SDK already adds its Android libraries through Gradle, so copied .aar files of the same libraries " +
                "cause \"Duplicate class\" errors in the Android build.\n" +
                $"{fix}, then run Assets > External Dependency Manager > Android Resolver > Force Resolve.";
        }
    }
}
