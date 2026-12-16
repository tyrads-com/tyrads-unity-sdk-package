using System;
using JetBrains.Annotations;
using TyrAds.Data;

namespace TyrAds.Internal.Settings
{
    [Serializable]
    internal class GeneralSessionData
    {
        public string UserId;
        public string Language;
        public bool IsPrivacyPolicyAccepted;
        public bool IsUsageStatsAccessGranted;

        [CanBeNull]
        public string GoogleIntegrity { get; set; }
        public PremiumWidgetVisualizationType PremiumWidgetVisualizationType { get; set; } =
            PremiumWidgetVisualizationType.ListView;
    }
}
