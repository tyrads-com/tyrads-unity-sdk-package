using TyrAds.Internal.Settings;

namespace TyrAds.Internal.Infrastructure.Services.Session
{
    internal interface ISessionProvider : IService
    {
        SessionData CurrentSession { get; }
        string CurrentSessionToken { get; }
        bool IsInitialized { get; }
        bool IsBlocked { get; }

        string GetEncryptionKey();
    }
}
