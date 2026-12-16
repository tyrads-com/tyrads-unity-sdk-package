using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Services.OffersRouting;
using TyrAds.Internal.Infrastructure.Services.PushNotification.Data;

namespace TyrAds.Internal.Infrastructure.Services.PushNotification
{
    internal class NoNotificationService : IPushNotificationService
    {
        public void Initialize()
        {
        }

        public bool HasPermission()
        {
            return false;
        }

        public Task<string> GetTokenAsync()
        {
            return Task.FromResult<string>(null);
        }

        public Task ResolvePermissionAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        public void CheckPendingDeepLink(IOffersRoutingService offersRoutingService)
        {
        }
#pragma warning disable 67
        public event Action<PushNotificationData> NotificationReceived;
        public event Action<PushNotificationData> NotificationClicked;
#pragma warning restore 67
    }
}
