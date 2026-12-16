#if UNITY_IOS && !UNITY_EDITOR
using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.NativePluginFactory;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.StaticData;

namespace TyrAds.iOS
{
    internal class IOSNativePluginFactory : NativePluginFactory
    {
        protected override INativePlugin CreateImplementation(IStaticDataService staticDataService, IPushNotificationService pushNotificationService) => new IOSPlugin(staticDataService, pushNotificationService, new AsyncPoller());
    }
}

#endif
