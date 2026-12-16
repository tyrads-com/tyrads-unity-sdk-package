using System;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;

namespace TyrAds.Internal.UI.InitializationWizard
{
    internal interface IInitializationWizard : IDisposable
    {
        event Action InitializationCompleted;
        event Action UsageStatsPermissionRequested;
        event Action Rejected;

        void Initialize(IStaticDataService staticDataService, ISessionProvider sessionProvider);
        void ShowInitializationUI();
        void PermitConsentUsageStatsGranted();
    }
}
