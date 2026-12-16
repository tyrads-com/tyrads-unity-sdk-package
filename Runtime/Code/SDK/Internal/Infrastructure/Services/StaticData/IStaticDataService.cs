using System;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.StaticData
{
    internal interface IStaticDataService : IService
    {
        event Action PremiumWidgetStyleUpdated;

        string UserId { get; set; }
        string GoogleIntegrity { get; set; }
        string Language { get; set; }
        bool IsPrivacyPolicyAccepted { get; set; }
        bool IsUsageStatsAccessGranted { get; set; }
        bool IsPrivacyPolicyPageEnabled { get; }
        bool IsUsageStatsPermitAccessEnabled { get; }
        bool IsPushNotificationPermissionResolved { get; set; }
        PremiumWidgetVisualizationType PremiumWidgetVisualizationType { get; set; }
        ScreenOrientationPreference? ScreenOrientationPref { get; set; }

        bool IsUserDataObtained();

        internal void SetPrivacyPolicyPageAvailability(bool isEnabled);
        internal void SetUsageStatsPermitPageAvailability(bool isEnabled);
    }
}
