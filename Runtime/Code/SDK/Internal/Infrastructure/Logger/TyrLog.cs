using System;
using System.Runtime.CompilerServices;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Logger
{
    internal static class TyrLog
    {
        private static volatile ITyrLogger _current = NullLogger.Instance;

        internal static event Action LogLevelChanged;

        internal static ITyrLogger Current => _current;

        internal static TyrLogLevels LogLevel
        {
            get => _current.LogLevel;
            set
            {
                _current.LogLevel = value;
                LogLevelChanged?.Invoke();
            }
        }

        internal static bool IsConsoleOutputEnabled
        {
            get => _current.IsConsoleOutputEnabled;
            set => _current.IsConsoleOutputEnabled = value;
        }

        internal static bool IsTraceEnabled => _current.IsTraceEnabled;

        internal static void SetLogger(ITyrLogger logger)
        {
            _current = logger ?? NullLogger.Instance;
            LogLevelChanged?.Invoke();
        }

        internal static bool IsEnabled(TyrLogLevels level)
        {
            return (_current.LogLevel & level) != 0;
        }

        internal static void Native(
            TyrLogLevels level,
            string nativeTag,
            string message,
            DateTime timestampUtc)
        {
            Current.LogNative(level, nativeTag, message, timestampUtc);
        }

        internal static void Verbose(
            string message,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(TyrLogLevels.Verbose, message, tag, new CallerInfo(member, file, line));
        }

        internal static void Debug(
            string message,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(TyrLogLevels.Debug, message, tag, new CallerInfo(member, file, line));
        }

        internal static void Info(
            string message,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(TyrLogLevels.Info, message, tag, new CallerInfo(member, file, line));
        }

        internal static void Warning(
            string message,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(TyrLogLevels.Warning, message, tag, new CallerInfo(member, file, line));
        }

        internal static void Error(
            string message,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(TyrLogLevels.Error, message, tag, new CallerInfo(member, file, line));
        }

        internal static void Exception(
            string message,
            Exception e,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Exception(message, e, tag, new CallerInfo(member, file, line));
        }

        internal static void LogWithPayload(
            TyrLogLevels level,
            SanitizedLogPayload payload,
            string tag,
            [CallerMemberName] string member = "",
            [CallerFilePath] string file = "",
            [CallerLineNumber] int line = 0)
        {
            Current.Log(level, payload, tag, new CallerInfo(member, file, line));
        }
    }
}
