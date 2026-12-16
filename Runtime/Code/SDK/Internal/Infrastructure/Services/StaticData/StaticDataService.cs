using System;
using System.IO;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Settings;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.StaticData
{
    internal class StaticDataService : IStaticDataService, IResettable
    {
        public event Action PremiumWidgetStyleUpdated;

        private readonly ISessionRegistrator _sessionProvider;
        private readonly string _sessionFileName;
        private readonly string _filePathToSaveSession;

        private GeneralSessionData _generalSessionDataSettings = new();

        public bool IsPrivacyPolicyPageEnabled { get; private set; } = true;
        public bool IsUsageStatsPermitAccessEnabled { get; private set; } =
            Application.platform != RuntimePlatform.IPhonePlayer;

        public string UserId
        {
            get => _generalSessionDataSettings.UserId;
            set
            {
                _generalSessionDataSettings.UserId = value;
                SaveSessionToDisk();
            }
        }

        public string GoogleIntegrity
        {
            get => _generalSessionDataSettings.GoogleIntegrity;
            set
            {
                if (string.IsNullOrEmpty(value))
                {
                    TyrLog.Warning("Play Integrity is empty and will be ignored", LogTag.Auth);
                    _generalSessionDataSettings.GoogleIntegrity = string.Empty;

                    return;
                }

                // Not persisted to disk intentionally — the Play Integrity token is ephemeral and must be re-fetched each session
                _generalSessionDataSettings.GoogleIntegrity = value;
                TyrLog.Debug("Google Integrity successfully updated", LogTag.Auth);
            }
        }

        public string Language
        {
            get => _generalSessionDataSettings.Language;
            set
            {
                _generalSessionDataSettings.Language = value;
                SaveSessionToDisk();
            }
        }

        public bool IsUsageStatsAccessGranted
        {
            get => _generalSessionDataSettings.IsUsageStatsAccessGranted;
            set
            {
                _generalSessionDataSettings.IsUsageStatsAccessGranted = value;
                SaveSessionToDisk();
            }
        }

        public bool IsPushNotificationPermissionResolved { get; set; } = false;

        public bool IsPrivacyPolicyAccepted
        {
            get => _generalSessionDataSettings.IsPrivacyPolicyAccepted;
            set
            {
                _generalSessionDataSettings.IsPrivacyPolicyAccepted = value;
                SaveSessionToDisk();
            }
        }

        public PremiumWidgetVisualizationType PremiumWidgetVisualizationType
        {
            get => _generalSessionDataSettings.PremiumWidgetVisualizationType;
            set
            {
                _generalSessionDataSettings.PremiumWidgetVisualizationType = value;
                PremiumWidgetStyleUpdated.TryToCall();
            }
        }

        public ScreenOrientationPreference? ScreenOrientationPref { get; set; }

        public StaticDataService(ISessionRegistrator sessionProvider, string sessionFileName)
        {
            _sessionProvider = sessionProvider;
            _sessionFileName = sessionFileName;
            _filePathToSaveSession = Path.Combine(Application.persistentDataPath, _sessionFileName);
        }

        public void Reset()
        {
            ClearUserData();
        }

        public bool IsUserDataObtained()
        {
            return _generalSessionDataSettings.IsPrivacyPolicyAccepted &&
                _generalSessionDataSettings.IsUsageStatsAccessGranted;
        }

        void IStaticDataService.SetPrivacyPolicyPageAvailability(bool isEnabled)
        {
            IsPrivacyPolicyPageEnabled = isEnabled;
        }

        void IStaticDataService.SetUsageStatsPermitPageAvailability(bool isEnabled)
        {
            IsUsageStatsPermitAccessEnabled = isEnabled && Application.platform != RuntimePlatform.IPhonePlayer;
        }

        public void Dispose()
        {
        }

        public void LoadAll()
        {
            LoadTyrSDKSettings();
            LoadSession();
        }

        public void ClearUserData(bool shouldSave = true)
        {
            TyrLog.Verbose("Clear user session", LogTag.Storage);
            _generalSessionDataSettings = new GeneralSessionData();

            if (shouldSave)
            {
                SaveSessionToDisk();
            }
        }

        private void LoadTyrSDKSettings()
        {
            TyrSDKSettings tyrSDKSettings = Resources.Load<TyrSDKSettings>(AssetsPath.TyrSdkSettingsPath);

            if (tyrSDKSettings == null)
            {
                TyrLog.Error("Failed to find TyrSDKSettings ScriptableObject at path", LogTag.Storage);
                return;
            }

            TyrLog.LogLevel = tyrSDKSettings.LogLevel;
            TyrLog.IsConsoleOutputEnabled = tyrSDKSettings.IsConsoleOutputEnabled;
            TyrLog.Debug("Loaded sdk settings", LogTag.Storage);
            IsPrivacyPolicyPageEnabled = tyrSDKSettings.IsPrivacyPolicyPageEnabled;

            IsUsageStatsPermitAccessEnabled = tyrSDKSettings.IsUsageStatsPermitAccessEnabled &&
                Application.platform != RuntimePlatform.IPhonePlayer;

            ScreenOrientationPreference? orientationSettings =
                tyrSDKSettings.ScreenOrientationPreference == ScreenOrientationPreference.None
                    ? null
                    : tyrSDKSettings.ScreenOrientationPreference;

            ScreenOrientationPref = orientationSettings;

            _sessionProvider.RegisterSessionConfig(tyrSDKSettings.GetCredentialForCurrentPlatform());
        }

        private void LoadSession()
        {
            SessionFileUtils.DeleteSessionFiles(_sessionFileName);

            if (File.Exists(_filePathToSaveSession))
            {
                LoadFromFile(_filePathToSaveSession);
                return;
            }

            TyrLog.Warning("No saved settings found", LogTag.Storage);
        }

        private void LoadFromFile(string path)
        {
            try
            {
                string json = File.ReadAllText(path);
                _generalSessionDataSettings = JsonConverter.FromJson<GeneralSessionData>(json);
                TyrLog.Debug("Loaded session data", LogTag.Storage);
            }
            catch (Exception e)
            {
                TyrLog.Error(
                    $"Failed to load session data. New data will be created. Exception: {e.Message}",
                    LogTag.Storage);

                _generalSessionDataSettings = new GeneralSessionData();
            }
        }

        private void SaveSessionToDisk()
        {
            try
            {
                string json = JsonUtility.ToJson(_generalSessionDataSettings);
                File.WriteAllText(_filePathToSaveSession, json);
            }
            catch (Exception e)
            {
                TyrLog.Error($"Failed to save session data. Exception: {e.Message}", LogTag.Storage);
            }
        }
    }
}
