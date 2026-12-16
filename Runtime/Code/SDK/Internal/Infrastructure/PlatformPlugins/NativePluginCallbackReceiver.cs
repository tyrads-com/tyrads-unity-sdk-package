using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.PlatformPlugins
{
    internal class NativePluginCallbackReceiver : MonoBehaviour
    {
        private const string NativeUnavailableReason = "NATIVE_UNAVAILABLE";
        private const string LoadErrorReason = "LOAD_ERROR";
        private INativePlugin _nativePlugin;
        private ITrackingService _trackingService;

        private ITyrSDKPluginController _tyrSDKPluginController;

        private ITyrSDKPluginController SDKPluginController
        {
            get
            {
                _tyrSDKPluginController ??= ServicesLocator.Container.Single<ITyrSDKPluginController>();
                return _tyrSDKPluginController;
            }
        }
        private ITrackingService TrackingService
        {
            get
            {
                _trackingService ??= ServicesLocator.Container.Single<ITrackingService>();
                return _trackingService;
            }
        }

        private TyrSDKPlugin TyrSDKPlugin => GetComponentInParent<TyrSDKPlugin>();

        public void SetLanguage(string languageCode)
        {
            SDKPluginController?.SetLanguage(languageCode);
        }

        internal static void ForwardNativeLog(string payload)
        {
            if (NativeLogParser.TryParse(payload, out NativeLogPayload log))
            {
                Forward(log);
            }
        }

        private static void Forward(NativeLogPayload log)
        {
            TyrLog.Native(log.Level, log.Tag, log.Message, log.TimestampUtc);
        }

        private static OfferwallFailReason MapReason(string reasonCode)
        {
            return reasonCode switch
            {
                NativeUnavailableReason => OfferwallFailReason.NativePluginUnavailable,
                LoadErrorReason => OfferwallFailReason.LoadError,
                _ => OfferwallFailReason.Unknown,
            };
        }

        public void OnNativeLog(string payload)
        {
            ForwardNativeLog(payload);
        }

        public void HandleFrameClosed()
        {
            TrackingService?.SendTrackingEvent(TyrConstants.TrackingEvents.Closed);
            TyrSDKPlugin?.NotifyOfferwallClosed();
        }

        public void HandleFrameOpened()
        {
            TyrSDKPlugin?.NotifyOfferwallOpened();
        }

        public void HandleFrameFailed(string reasonCode)
        {
            TyrSDKPlugin?.NotifyOfferwallShowFailed(MapReason(reasonCode));
        }

        public void HandleFrameFailed(OfferwallFailReason reasonCode)
        {
            TyrSDKPlugin?.NotifyOfferwallShowFailed(reasonCode);
        }
    }
}
