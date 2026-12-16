using System;
using TyrAds.Internal.Infrastructure.Logger;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Initializer
{
    internal static class TyrAdsSDKPluginInitialization
    {
        public static string LastBootstrapFailure { get; private set; }

        // Runs first on every play session, also when Enter Play Mode skips the domain reload, so log subscribers
        // from the previous session do not leak into this one.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetLogSubscribers()
        {
            LogEventDispatcher.Reset();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializePluginAutomatically()
        {
            try
            {
                LogEventDispatcher.CaptureMainThread();

                if (Bootstrapper.IsInitialized)
                {
                    return;
                }

                TyrLog.SetLogger(new TyrUnityLogger());
                Bootstrapper bootstrapper = new();
                bootstrapper.RegisterServices();
            }
            catch (Exception ex)
            {
                LastBootstrapFailure = ex.Message;
                TyrLog.Exception($"Failed to auto-initialize TyrAdsSDK services: {ex.Message}", ex, LogTag.Core);
            }
        }
    }
}
