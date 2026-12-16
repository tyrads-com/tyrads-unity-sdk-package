#if UNITY_EDITOR
using System;
using TyrAds.Data;
using TyrAds.Internal.Utility;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows.Pages
{
    internal class SettingsPageDrawer
    {
        private const string AndroidManifestInfoLabel =
            "The SDK adds these permissions to your app's manifest automatically, but ensure the following entries are added to AndroidManifest.xml: " +
            "READ_PHONE_STATE is optional and is not declared by the SDK; declare it yourself if your app uses it.";
        private const string AndroidManifestInfo =
            "<uses-permission android:name=\"android.permission.PACKAGE_USAGE_STATS\" tools:ignore=\"ProtectedPermissions\" />\n" +
            "<uses-permission android:name=\"android.permission.READ_PHONE_STATE\" />\n" +
            "<uses-permission android:name=\"android.permission.INTERNET\" />\n" +
            "<uses-permission android:name=\"android.permission.ACCESS_NETWORK_STATE\" />\n" +
            "<uses-permission android:name=\"com.google.android.gms.permission.AD_ID\" />\n";
        private const string StatsUsagePermitIOSNote =
            "Note: The Usage Stats Permit page is Android-only and is ignored on iOS.";
        private const string StatsUsagePermitAndroidInfoLabel =
            "The SDK adds PACKAGE_USAGE_STATS automatically. If your app hides the Usage Stats Permit page and doesn't need it, " +
            "you can remove it by adding this inside the <manifest> tag of Assets/Plugins/Android/AndroidManifest.xml";
        private const string StatsUsagePermitAndroidInfo =
            "<uses-permission android:name=\"android.permission.PACKAGE_USAGE_STATS\" tools:node=\"remove\" />";
        private const string ManifestConfigurationInfoLabel = "Manifest configuration info";
        private const string InitializationWizardSettingsLabel = "Initialization Wizard Settings";
        private const string LogLevelPropertyName = "logLevel";
        private const string IsConsoleOutputEnabledPropertyName = "isConsoleOutputEnabled";
        private const string IsPrivacyPolicyPropertyName = "isPrivacyPolicyPageEnabled";
        private const string IsUsageStatsPermitAccessPropertyName = "isUsageStatsPermitAccessEnabled";
        private const string ScreenOrientationPreferencePropertyName = "screenOrientationPreference";

        private readonly GUIContent _logLevelGuiContent = new(
            "Log Level",
            "Set allowed log levels which will be visible in the console.");
        private readonly GUIContent _isConsoleOutputEnabledGuiContent = new(
            "Write Logs To Console",
            "If false, SDK logs are not written to the Unity console. TyrSDKLogs.LogReceived still receives them.");
        private readonly GUIContent _isPrivacyPolicyPageGuiContent = new(
            "Show Privacy Policy Page",
            "If true, show an initialization page with Privacy Policy & Terms of Services.");
        private readonly GUIContent _isUsageStatsPermitAccessGuiContent = new(
            "Show Usage Stats Permit Page",
            "If true, show an initialization page with request Usage Stats Permit access.");
        private readonly GUIContent _screenOrientationPreferenceGuiContent = new(
            "Screen Orientation Preference",
            "Sets the screen orientation preference for the SDK's iframe. 'None' uses Unity player settings.");
        private readonly GUIStyle _readOnlyStyle = new(EditorStyles.textArea)
        {
            wordWrap = false,
        };
        private readonly SerializedProperty _logLevelProperty;
        private readonly SerializedProperty _isConsoleOutputEnabledProperty;
        private readonly SerializedProperty _isPrivacyPolicyPageEnabledProperty;
        private readonly SerializedProperty _isUsageStatsPermitAccessEnabledProperty;
        private readonly SerializedProperty _screenOrientationPreferenceProperty;
        private readonly Action _onChangeCallback;

        private int _logLevelValue;
        private bool _isConsoleOutputEnabledValue;
        private bool _isPrivacyPolicyPageEnabledValue;
        private bool _isUsageStatsPermitAccessEnabledValue;
        private ScreenOrientationPreference _screenOrientationPreferenceValue;
        private bool _isManifestInfoFoldoutOpen;

        public SettingsPageDrawer(SerializedObject settingsSerializedObject, Action onChangeCallback)
        {
            _onChangeCallback = onChangeCallback;
            _logLevelProperty = settingsSerializedObject.FindProperty(LogLevelPropertyName);
            _isConsoleOutputEnabledProperty = settingsSerializedObject.FindProperty(IsConsoleOutputEnabledPropertyName);
            _isPrivacyPolicyPageEnabledProperty = settingsSerializedObject.FindProperty(IsPrivacyPolicyPropertyName);

            _isUsageStatsPermitAccessEnabledProperty =
                settingsSerializedObject.FindProperty(IsUsageStatsPermitAccessPropertyName);

            _screenOrientationPreferenceProperty =
                settingsSerializedObject.FindProperty(ScreenOrientationPreferencePropertyName);

            _logLevelValue = _logLevelProperty.enumValueFlag;
            _isConsoleOutputEnabledValue = _isConsoleOutputEnabledProperty.boolValue;
            _isPrivacyPolicyPageEnabledValue = _isPrivacyPolicyPageEnabledProperty.boolValue;
            _isUsageStatsPermitAccessEnabledValue = _isUsageStatsPermitAccessEnabledProperty.boolValue;

            _screenOrientationPreferenceValue =
                (ScreenOrientationPreference)_screenOrientationPreferenceProperty.enumValueIndex;
        }

        public void DrawSettingsPage()
        {
            DrawLogLevelElement();
            DrawUsageStatsPermitElements();
            DrawScreenOrientationPreferenceElement();
            DrawAndroidManifestInfo();

            if (IsSettingsChanged())
            {
                _onChangeCallback.TryToCall();
            }
        }

        public void ApplyChanges()
        {
            _logLevelProperty.enumValueFlag = _logLevelValue;
            _isConsoleOutputEnabledProperty.boolValue = _isConsoleOutputEnabledValue;
            _isPrivacyPolicyPageEnabledProperty.boolValue = _isPrivacyPolicyPageEnabledValue;
            _isUsageStatsPermitAccessEnabledProperty.boolValue = _isUsageStatsPermitAccessEnabledValue;
            _screenOrientationPreferenceProperty.enumValueIndex = (int)_screenOrientationPreferenceValue;
        }

        private void DrawLogLevelElement()
        {
            TyrLogLevels selectedFlags = (TyrLogLevels)EditorGUILayout.EnumFlagsField(
                _logLevelGuiContent,
                (TyrLogLevels)_logLevelValue);

            _logLevelValue = (int)selectedFlags;

            _isConsoleOutputEnabledValue = EditorGUILayout.Toggle(
                _isConsoleOutputEnabledGuiContent,
                _isConsoleOutputEnabledValue);

            EditorGUILayout.Space(5f);
        }

        private void DrawUsageStatsPermitElements()
        {
            EditorHelper.BeginBox(false);
            EditorGUILayout.LabelField(InitializationWizardSettingsLabel, EditorStyles.boldLabel);
            EditorHelper.Space(2);

            _isPrivacyPolicyPageEnabledValue = EditorGUILayout.Toggle(
                _isPrivacyPolicyPageGuiContent,
                _isPrivacyPolicyPageEnabledValue);

            _isUsageStatsPermitAccessEnabledValue = EditorGUILayout.Toggle(
                _isUsageStatsPermitAccessGuiContent,
                _isUsageStatsPermitAccessEnabledValue);

            EditorHelper.Space(2);
            EditorGUILayout.HelpBox(StatsUsagePermitIOSNote, MessageType.Warning);
            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(StatsUsagePermitAndroidInfoLabel, EditorStyles.boldLabel);

            float height = _readOnlyStyle.CalcHeight(
                new GUIContent(StatsUsagePermitAndroidInfo),
                EditorGUIUtility.currentViewWidth);

            EditorGUILayout.SelectableLabel(StatsUsagePermitAndroidInfo, _readOnlyStyle, GUILayout.Height(height));
            EditorGUILayout.EndVertical();
            EditorHelper.EndBox();
        }

        private void DrawScreenOrientationPreferenceElement()
        {
            EditorHelper.BeginBox(false);
            EditorGUILayout.LabelField("Iframe Settings", EditorStyles.boldLabel);
            EditorHelper.Space(2);

            _screenOrientationPreferenceValue = (ScreenOrientationPreference)EditorGUILayout.EnumPopup(
                _screenOrientationPreferenceGuiContent,
                _screenOrientationPreferenceValue);

            EditorHelper.EndBox();
        }

        private void DrawAndroidManifestInfo()
        {
            EditorGUILayout.Space(25f);
            EditorGUILayout.LabelField(string.Empty, GUI.skin.horizontalSlider);

            _isManifestInfoFoldoutOpen = EditorGUILayout.Foldout(
                _isManifestInfoFoldoutOpen,
                ManifestConfigurationInfoLabel,
                true);

            if (!_isManifestInfoFoldoutOpen)
            {
                return;
            }

            EditorGUILayout.BeginVertical();
            EditorGUILayout.LabelField(AndroidManifestInfoLabel, EditorStyles.boldLabel);

            float height = _readOnlyStyle.CalcHeight(
                new GUIContent(AndroidManifestInfo),
                EditorGUIUtility.currentViewWidth);

            EditorGUILayout.SelectableLabel(AndroidManifestInfo, _readOnlyStyle, GUILayout.Height(height));
            EditorGUILayout.EndVertical();
        }

        private bool IsSettingsChanged()
        {
            return _logLevelValue != _logLevelProperty.enumValueFlag ||
                _isConsoleOutputEnabledValue != _isConsoleOutputEnabledProperty.boolValue ||
                _isPrivacyPolicyPageEnabledValue != _isPrivacyPolicyPageEnabledProperty.boolValue ||
                _isUsageStatsPermitAccessEnabledValue != _isUsageStatsPermitAccessEnabledProperty.boolValue ||
                _screenOrientationPreferenceValue !=
                (ScreenOrientationPreference)_screenOrientationPreferenceProperty.enumValueIndex;
        }
    }
}
#endif
