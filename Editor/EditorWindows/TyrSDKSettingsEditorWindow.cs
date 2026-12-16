#if UNITY_EDITOR
using System;
using TyrAds.Editor.EditorWindows.Pages;
using TyrAds.Internal.Settings;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows
{
    internal class TyrSDKSettingsEditorWindow : EditorWindow
    {
        private const string MenuItemPath = "TyrSDK/TyrSDK Settings";
        private const string TyrSDKSettingsTitle = "TyrSDK Settings";
        private const string TyrSDKCredentialsTitle = "Credentials";
        private const string SettingsTitle = "Settings";
        private const string AboutTitle = "About";
        private const string SaveSettingsButtonText = "Save Settings";
        private const float WindowDefaultWidth = 800;
        private const float WindowDefaultHeight = 600;

        private readonly string[] _pageTitles = { TyrSDKCredentialsTitle, SettingsTitle, AboutTitle, };
        private AboutPageDrawer _aboutPageDrawer;
        private CredentialPageDrawer _credentialPageDrawer;
        private SerializedProperty _credentialsProperty;

        private int _page;
        private Vector2 _scrollPosition = Vector2.zero;

        private TyrSDKSettings _settings;
        private SettingsPageDrawer _settingsPageDrawer;
        private SerializedObject _settingsSerializedObject;

        private void OnEnable()
        {
            FindSettings();

            titleContent = new GUIContent(TyrSDKSettingsTitle);
        }

        private void OnGUI()
        {
            FindSettings();

            EditorHelper.DrawHeader(TyrSDKSettingsTitle);

            if (_settings == null)
            {
                EditorGUILayout.HelpBox(
                    "Unable to load TyrSDK settings. Please ensure 'TyrSDKSettings.asset' exists or is correctly created.",
                    MessageType.Error);

                return;
            }

            _settingsSerializedObject.UpdateIfRequiredOrScript();
            bool pageChanged = DrawToolbar();

            if (pageChanged)
            {
                Repaint();
                return;
            }

            EditorHelper.Space(2);
            EditorGUILayout.BeginVertical();
            _scrollPosition = EditorGUILayout.BeginScrollView(_scrollPosition, false, false);

            EditorGUI.BeginChangeCheck();
            DrawTabPage();

            if (EditorGUI.EndChangeCheck())
            {
                _settingsSerializedObject.ApplyModifiedProperties();
            }

            EditorHelper.Space(2);
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        public override void SaveChanges()
        {
            if (_settings == null)
            {
                return;
            }

            bool isCredentialsValid = _credentialPageDrawer?.HasNoValidationError() ?? false;

            if (!isCredentialsValid)
            {
                Repaint();
                _credentialPageDrawer?.PrintValidationWarnings();
                Debug.LogWarning("SDK settings not saved — validation failed.");
                return;
            }

            _settingsSerializedObject.Update();
            _credentialPageDrawer.ApplyChanges(_settingsSerializedObject);
            _settingsPageDrawer.ApplyChanges();
            _settingsSerializedObject.ApplyModifiedProperties();
            _settingsSerializedObject.UpdateIfRequiredOrScript();
            EditorUtility.SetDirty(_settings);
            AssetDatabase.SaveAssets();
            Debug.Log("TyrSDK settings was saved.");

            base.SaveChanges();
        }

        private void DrawTabPage()
        {
            EditorHelper.BeginBox();

            switch (_page)
            {
                default:

                    _credentialPageDrawer?.DrawTyrSDKSettingsPage();
                    DrawSaveButton();
                    break;
                case 1:
                    _settingsPageDrawer?.DrawSettingsPage();
                    DrawSaveButton();
                    break;
                case 2:
                    _aboutPageDrawer?.DrawAboutPage();
                    break;
            }

            EditorHelper.EndBox();
        }

        private void FindSettings()
        {
            if (_settings != null)
            {
                return;
            }

            TyrSDKAssetsInitializer.InitializeSettings();
            _settings = AssetDatabase.LoadAssetAtPath<TyrSDKSettings>(AssetUtility.SettingsFilePathWithExtension);

            if (_settings == null)
            {
                string errorMessage = "TyrSDK Settings asset not found.";
                EditorGUILayout.HelpBox(errorMessage, MessageType.Error);
                Debug.LogError(errorMessage);

                return;
            }

            _settingsSerializedObject = new SerializedObject(_settings);
            _credentialPageDrawer = new CredentialPageDrawer(_settings, RegisterUnsavedChanges);
            _settingsPageDrawer = new SettingsPageDrawer(_settingsSerializedObject, RegisterUnsavedChanges);
            _aboutPageDrawer = new AboutPageDrawer();

            hasUnsavedChanges = false;
        }

        private void RegisterUnsavedChanges()
        {
            hasUnsavedChanges = true;
        }

        private bool DrawToolbar()
        {
            int prevPage = _page;
            GUIStyle toolbarStyle = new(EditorStyles.toolbarButton);
            _page = GUILayout.Toolbar(_page, _pageTitles, toolbarStyle, GUI.ToolbarButtonSize.FitToContents);

            return prevPage != _page;
        }

        private void DrawSaveButton()
        {
            EditorHelper.Space(2);
            bool isEnabled = GUI.enabled;
            bool hasNoWarning = _credentialPageDrawer?.HasNoValidationError() ?? false;
            GUI.enabled = hasNoWarning;

            if (GUILayout.Button(SaveSettingsButtonText))
            {
                SaveChanges();
            }

            GUI.enabled = isEnabled;
        }

        [MenuItem(MenuItemPath, false, 0)]
        public static void OpenSettingsWindow()
        {
            try
            {
                TyrSDKSettingsEditorWindow window = GetWindow<TyrSDKSettingsEditorWindow>(
                    true,
                    TyrSDKSettingsTitle,
                    true);

                Rect main = EditorGUIUtility.GetMainWindowPosition();
                float x = main.x + (main.width - WindowDefaultWidth) * 0.5f;
                float y = main.y + (main.height - WindowDefaultHeight) * 0.5f;
                window.position = new Rect(x, y, WindowDefaultWidth, WindowDefaultHeight);
                window.Show();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to open TyrSDK Settings window: {e.Message}");
            }
        }
    }
}
#endif
