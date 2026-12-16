using System;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using UnityEngine;

namespace TyrAds.Internal.Settings
{
    [Serializable]
    internal class TyrSDKSettings : ScriptableObject
    {
        [SerializeField] private SessionConfig authenticationCredential = new();
        [SerializeField] private PlatformCredentialOverride androidCredentialOverride = new();
        [SerializeField] private PlatformCredentialOverride iosCredentialOverride = new();
        [SerializeField] private TyrLogLevels logLevel = TyrLogLevels.Warning | TyrLogLevels.Error;
        [SerializeField] private bool isConsoleOutputEnabled = true;
        [SerializeField] private bool isPrivacyPolicyPageEnabled = true;
        [SerializeField] private bool isUsageStatsPermitAccessEnabled = true;
        [SerializeField]
        private ScreenOrientationPreference screenOrientationPreference = ScreenOrientationPreference.None;

        public SessionConfig Credential => authenticationCredential;
        public PlatformCredentialOverride AndroidCredentialOverride => androidCredentialOverride;
        public PlatformCredentialOverride IOSCredentialOverride => iosCredentialOverride;

        public TyrLogLevels LogLevel
        {
            get => logLevel;
            set => logLevel = value;
        }

        public bool IsConsoleOutputEnabled
        {
            get => isConsoleOutputEnabled;
            set => isConsoleOutputEnabled = value;
        }

        public bool IsPrivacyPolicyPageEnabled
        {
            get => isPrivacyPolicyPageEnabled;
            set => isPrivacyPolicyPageEnabled = value;
        }

        public bool IsUsageStatsPermitAccessEnabled
        {
            get => isUsageStatsPermitAccessEnabled;
            set => isUsageStatsPermitAccessEnabled = value;
        }

        public ScreenOrientationPreference ScreenOrientationPreference
        {
            get => screenOrientationPreference;
            set => screenOrientationPreference = value;
        }

        /// <summary>
        /// Returns the credential for the platform this code is compiled for.
        /// In the Editor this follows the active build target.
        /// </summary>
        public SessionConfig GetCredentialForCurrentPlatform()
        {
#if UNITY_IOS
            return GetCredentialFor(RuntimePlatform.IPhonePlayer);
#elif UNITY_ANDROID
            return GetCredentialFor(RuntimePlatform.Android);
#else
            return authenticationCredential;
#endif
        }

        public SessionConfig GetCredentialFor(RuntimePlatform platform)
        {
            PlatformCredentialOverride platformOverride = platform switch
            {
                RuntimePlatform.Android => androidCredentialOverride,
                RuntimePlatform.IPhonePlayer => iosCredentialOverride,
                _ => null,
            };

            if (platformOverride is not { IsEnabled: true, })
            {
                return authenticationCredential;
            }

            if (platformOverride.Credential == null || !platformOverride.Credential.IsValid())
            {
                TyrLog.Warning(
                    $"{platform} credential override is enabled but incomplete. The default credential is used.",
                    LogTag.Auth);

                return authenticationCredential;
            }

            return platformOverride.Credential;
        }
    }
}
