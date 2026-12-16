using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.Settings;

namespace TyrAds.Internal.Infrastructure.Services.Session
{
    internal class SessionProvider : ISessionRegistrator, IResettable
    {
        private string _blockedSessionToken = string.Empty;

        public SessionData CurrentSession { get; private set; } = new();
        public SessionConfig RegisteredSessionConfig { get; private set; }

        public string CurrentSessionToken => IsBlocked ? _blockedSessionToken : CurrentSession.ApiToken;
        public bool IsInitialized => CurrentSession.IsInitialized();
        public bool IsBlocked => !string.IsNullOrEmpty(_blockedSessionToken);

        public void Reset()
        {
            CurrentSession = new SessionData();
            _blockedSessionToken = string.Empty;
        }

        public void RegisterSessionConfig(SessionConfig authenticationConfig)
        {
            if (authenticationConfig == null || !authenticationConfig.IsValid())
            {
                TyrLog.Warning("Attempting to register TyrSDK with an empty APIKey, APISecret.", LogTag.Auth);
                return;
            }

            if (RegisteredSessionConfig != null)
            {
                TyrLog.Warning("Override a registered credential.", LogTag.Auth);
            }

            RegisteredSessionConfig = authenticationConfig;
            TyrLog.Info("Registered session config", LogTag.Auth);
        }

        public void RegisterSession(InitializeData initializeData)
        {
            if (RegisteredSessionConfig == null)
            {
                TyrLog.Error("Credential was not registered.", LogTag.Auth);
                return;
            }

            if (CurrentSession.IsInitialized())
            {
                TyrLog.Error("Session has already initialized.", LogTag.Auth);
                return;
            }

            SessionData sessionData = new(
                RegisteredSessionConfig,
                initializeData.token,
                initializeData.appInfo?.premiumColor,
                initializeData.appInfo?.mainColor);

            CurrentSession = sessionData;
            _blockedSessionToken = string.Empty;
            TyrLog.Info("User session initialized.", LogTag.Auth);
        }

        public void RegisterBlockedSession(string blockedToken)
        {
            _blockedSessionToken = blockedToken;
        }

        public string GetEncryptionKey()
        {
            return RegisteredSessionConfig != null
                ? RegisteredSessionConfig.EncryptionKey
                : string.Empty;
        }

        public void Dispose()
        {
            Reset();
            RegisteredSessionConfig = null;
        }
    }
}
