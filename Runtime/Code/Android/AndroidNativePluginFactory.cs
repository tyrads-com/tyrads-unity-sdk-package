#if UNITY_ANDROID && !UNITY_EDITOR
using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.NativePluginFactory;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.StaticData;

namespace TyrAds.Android
{
    internal class AndroidNativePluginFactory : NativePluginFactory
    {
        protected override INativePlugin CreateImplementation(IStaticDataService staticDataService, IPushNotificationService pushNotificationService) => new AndroidPlugin(staticDataService, pushNotificationService, new AsyncPoller());
    }
}

#endif
