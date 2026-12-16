using System;
using System.Collections.Generic;
using TyrAds.Data;
using TyrAds.Internal.Settings;
using TyrAds.Internal.Utility;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows.Pages
{
    internal class CredentialPageDrawer
    {
        private const string AuthenticationDataSubtitle = "Authentication Data";
        private const string DefaultSectionTitle = "Default";
        private const string AndroidSectionTitle = "Android";
        private const string IOSSectionTitle = "iOS";
        private const string DefaultGroupTitle = "Default Credentials";
        private const string OverrideGroupTitleFormat = "{0} Override";
        private const string DefaultSectionInfo = "Used on every platform that has no override enabled.";
        private const string OverrideSectionInfoFormat =
            "When enabled, {0} builds use these credentials instead of the default ones. " +
            "In the Editor, the active build target decides which credentials are used.";
        private const string DefaultCredentialPropertyName = "authenticationCredential";
        private const string AndroidOverridePropertyName = "androidCredentialOverride";
        private const string IOSOverridePropertyName = "iosCredentialOverride";
        private const string OverrideEnabledPropertyName = "_isEnabled";
        private const string OverrideCredentialPropertyName = "_credential";
        private const string ApiKeyPropertyName = "apiKey";
        private const string ApiSecretPropertyName = "apiSecret";
        private const string EncryptionKeyPropertyName = "encryptionKey";
        private const int EncryptionKeyLength = 32;
        private const float GroupSpacing = 6f;

        private readonly GUIContent _apiKeyGuiContent = new(
            "API Key",
            "Enter your TyrSDK API key found on your dashboard.");
        private readonly GUIContent _apiSecretGuiContent = new(
            "API Secret Key",
            "Enter your TyrSDK API Secret key found on your dashboard.");
        private readonly GUIContent _encryptionKeyGuiContent = new(
            "Encryption Key",
            "Enter your Encryption key found on your dashboard.");
        private readonly GUIContent _androidOverrideGuiContent = new(
            string.Format(OverrideGroupTitleFormat, AndroidSectionTitle),
            "Use separate credentials for Android builds.");
        private readonly GUIContent _iosOverrideGuiContent = new(
            string.Format(OverrideGroupTitleFormat, IOSSectionTitle),
            "Use separate credentials for iOS builds.");
        private readonly SessionConfig _defaultCredential;
        private readonly PlatformCredentialOverride _androidOverride;
        private readonly PlatformCredentialOverride _iosOverride;
        private readonly List<string> _validationErrors = new();
        private readonly Action _onValueChanged;

        public CredentialPageDrawer(TyrSDKSettings settingsAsset, Action onChangeCallback)
        {
            _defaultCredential = CopyCredential(settingsAsset.Credential);
            _androidOverride = CopyOverride(settingsAsset.AndroidCredentialOverride);
            _iosOverride = CopyOverride(settingsAsset.IOSCredentialOverride);
            _onValueChanged = onChangeCallback;
        }

        public void DrawTyrSDKSettingsPage()
        {
            EditorGUILayout.LabelField(AuthenticationDataSubtitle, EditorStyles.boldLabel);
            EditorGUILayout.Space(2f);

            DrawDefaultGroup();
            EditorGUILayout.Space(GroupSpacing);
            DrawOverrideGroup(AndroidSectionTitle, _androidOverrideGuiContent, _androidOverride);
            EditorGUILayout.Space(GroupSpacing);
            DrawOverrideGroup(IOSSectionTitle, _iosOverrideGuiContent, _iosOverride);

            TryDrawWarningsHelpBox();
        }

        public void ApplyChanges(SerializedObject settingsSerializedObject)
        {
            WriteCredential(settingsSerializedObject.FindProperty(DefaultCredentialPropertyName), _defaultCredential);
            WriteOverride(settingsSerializedObject.FindProperty(AndroidOverridePropertyName), _androidOverride);
            WriteOverride(settingsSerializedObject.FindProperty(IOSOverridePropertyName), _iosOverride);
        }

        public bool HasNoValidationError()
        {
            _validationErrors.Clear();

            bool isDefaultRequired = !(_androidOverride.IsEnabled && _iosOverride.IsEnabled);
            ValidateCredential(DefaultSectionTitle, _defaultCredential, isDefaultRequired);

            if (_androidOverride.IsEnabled)
            {
                ValidateCredential(AndroidSectionTitle, _androidOverride.Credential, true);
            }

            if (_iosOverride.IsEnabled)
            {
                ValidateCredential(IOSSectionTitle, _iosOverride.Credential, true);
            }

            return _validationErrors.Count == 0;
        }

        public void PrintValidationWarnings()
        {
            foreach (string warning in _validationErrors)
            {
                Debug.LogWarning(warning);
            }
        }

        private void DrawDefaultGroup()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField(DefaultGroupTitle, EditorStyles.boldLabel);
            EditorGUILayout.LabelField(DefaultSectionInfo, EditorStyles.wordWrappedMiniLabel);
            EditorGUI.BeginChangeCheck();

            DrawCredentialFields(_defaultCredential);

            if (EditorGUI.EndChangeCheck())
            {
                _onValueChanged.TryToCall();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawOverrideGroup(
            string platformTitle,
            GUIContent groupTitle,
            PlatformCredentialOverride platformOverride)
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUI.BeginChangeCheck();

            platformOverride.IsEnabled = EditorGUILayout.ToggleLeft(
                groupTitle,
                platformOverride.IsEnabled,
                EditorStyles.boldLabel);

            EditorGUILayout.LabelField(
                string.Format(OverrideSectionInfoFormat, platformTitle),
                EditorStyles.wordWrappedMiniLabel);

            using (new EditorGUI.DisabledScope(!platformOverride.IsEnabled))
            {
                DrawCredentialFields(platformOverride.Credential);
            }

            if (EditorGUI.EndChangeCheck())
            {
                _onValueChanged.TryToCall();
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawCredentialFields(SessionConfig credential)
        {
            credential.ApiKey = EditorGUILayout.TextField(_apiKeyGuiContent, credential.ApiKey);
            credential.ApiSecret = EditorGUILayout.TextField(_apiSecretGuiContent, credential.ApiSecret);
            credential.EncryptionKey = EditorGUILayout.TextField(_encryptionKeyGuiContent, credential.EncryptionKey);
        }

        private void ValidateCredential(string sectionTitle, SessionConfig credential, bool isRequired)
        {
            if (isRequired && string.IsNullOrEmpty(credential.ApiKey))
            {
                _validationErrors.Add($"{sectionTitle}: API Key cannot be empty.");
            }

            if (isRequired && string.IsNullOrEmpty(credential.ApiSecret))
            {
                _validationErrors.Add($"{sectionTitle}: API Secret cannot be empty.");
            }

            if (!string.IsNullOrEmpty(credential.EncryptionKey) &&
                credential.EncryptionKey.Length != EncryptionKeyLength)
            {
                _validationErrors.Add($"{sectionTitle}: Encryption Key must be {EncryptionKeyLength} characters long.");
            }
        }

        private void TryDrawWarningsHelpBox()
        {
            if (_validationErrors.Count <= 0)
            {
                return;
            }

            foreach (string warning in _validationErrors)
            {
                EditorGUILayout.HelpBox(warning, MessageType.Error);
            }
        }

        private static SessionConfig CopyCredential(SessionConfig source)
        {
            return source == null
                ? new SessionConfig()
                : new SessionConfig(source.ApiKey, source.ApiSecret, source.EncryptionKey);
        }

        private static PlatformCredentialOverride CopyOverride(PlatformCredentialOverride source)
        {
            return source == null
                ? new PlatformCredentialOverride()
                : new PlatformCredentialOverride(source.IsEnabled, CopyCredential(source.Credential));
        }

        private static void WriteOverride(
            SerializedProperty overrideProperty,
            PlatformCredentialOverride platformOverride)
        {
            if (overrideProperty == null)
            {
                Debug.LogError("TyrSDK settings asset has no credential override property. Overrides were not saved.");
                return;
            }

            overrideProperty.FindPropertyRelative(OverrideEnabledPropertyName).boolValue = platformOverride.IsEnabled;

            WriteCredential(
                overrideProperty.FindPropertyRelative(OverrideCredentialPropertyName),
                platformOverride.Credential);
        }

        private static void WriteCredential(SerializedProperty credentialProperty, SessionConfig credential)
        {
            credentialProperty.FindPropertyRelative(ApiKeyPropertyName).stringValue = credential.ApiKey ?? string.Empty;

            credentialProperty.FindPropertyRelative(ApiSecretPropertyName).stringValue =
                credential.ApiSecret ?? string.Empty;

            credentialProperty.FindPropertyRelative(EncryptionKeyPropertyName).stringValue =
                credential.EncryptionKey ?? string.Empty;
        }
    }
}
