using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Services.OffersRouting;
using TyrAds.Internal.Infrastructure.Services.PushNotification.Data;

namespace TyrAds.Internal.Infrastructure.Services.PushNotification
{
    internal interface IPushNotificationService
    {
        event Action<PushNotificationData> NotificationReceived;
        event Action<PushNotificationData> NotificationClicked;

        void Initialize();
        bool HasPermission();
        Task<string> GetTokenAsync();
        Task ResolvePermissionAsync(CancellationToken cancellationToken);
        void CheckPendingDeepLink(IOffersRoutingService offersRoutingService);
    }
}
