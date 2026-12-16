using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;

namespace TyrAds.Internal.Infrastructure.PlatformPlugins.Data
{
    internal class PlatformInitializationData
    {
        public readonly AdvertisingId AdvertisingId;
        public readonly DeviceData DeviceData;
        public readonly string PushNotificationToken;
        public readonly bool IsDegraded;

        public PlatformInitializationData(
            AdvertisingId advertisingId,
            DeviceData deviceData,
            string pushNotificationToken,
            bool isDegraded = false)
        {
            AdvertisingId = advertisingId;
            DeviceData = deviceData;
            PushNotificationToken = pushNotificationToken;
            IsDegraded = isDegraded;
        }
    }
}
