using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.Services.Session
{
    internal interface ISessionRegistrator : ISessionProvider
    {
        SessionConfig RegisteredSessionConfig { get; }

        void RegisterSessionConfig(SessionConfig authenticationConfig);
        void RegisterSession(InitializeData initializeData);
        void RegisterBlockedSession(string blockedToken);
    }
}
