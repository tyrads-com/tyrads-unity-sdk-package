using System;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;

namespace TyrAds
{
    /// <summary>
    /// Gives the host app access to the SDK's log output, for example to attach it to crash reports or support tickets.
    /// SDK logs are also written to the Unity console unless <see cref="IsConsoleOutputEnabled" /> is turned off.
    /// </summary>
    public static class TyrSDKLogs
    {
        /// <summary>
        /// Raised for every SDK log entry whose level is enabled in <see cref="LogLevel" />, from both the SDK's C# code and its
        /// native plugin. Always raised on the Unity main thread. Entries are plain text and already sanitized, and
        /// Error entries are safe to forward to a crash reporter. A handler that throws is reported to the Unity console
        /// and does not affect other handlers or the SDK. Entries the SDK logs while a handler is running are not raised
        /// again, so handlers may call SDK methods.
        /// </summary>
        public static event Action<TyrLogEntry> LogReceived
        {
            add => LogEventDispatcher.LogReceived += value;
            remove => LogEventDispatcher.LogReceived -= value;
        }

        /// <summary>
        /// Levels the SDK logs, both to the Unity console and to <see cref="LogReceived" />. This is a flags value, so
        /// include every level you want: enabling <see cref="TyrLogLevels.Info" /> does not enable
        /// <see cref="TyrLogLevels.Warning" /> or <see cref="TyrLogLevels.Error" />. The default comes from
        /// the Log Level field in the TyrSDK Settings window. Setting it replaces that value with the given levels;
        /// <see cref="TyrLogLevels.None" /> turns SDK logging off. Set it from the main thread,
        /// after scenes start loading (for example in <c>Awake</c>), because the SDK applies its settings before the
        /// first scene loads.
        /// </summary>
        public static TyrLogLevels LogLevel
        {
            get => TyrLog.LogLevel;
            set => TyrLog.LogLevel = value;
        }

        /// <summary>
        /// Whether the SDK writes its logs to the Unity console.
        /// Turn it off to handle SDK logs only through <see cref="LogReceived" />, for example to route them
        /// through your own logger without duplicate console lines; <see cref="LogReceived" /> keeps receiving entries
        /// and <see cref="LogLevel" /> still applies. The default comes from the Write Logs To Console toggle in the
        /// TyrSDK Settings window. Set it from the main thread, after scenes start loading (for example in
        /// <c>Awake</c>), because the SDK applies its settings before the first scene loads.
        /// </summary>
        public static bool IsConsoleOutputEnabled
        {
            get => TyrLog.IsConsoleOutputEnabled;
            set => TyrLog.IsConsoleOutputEnabled = value;
        }
    }
}
