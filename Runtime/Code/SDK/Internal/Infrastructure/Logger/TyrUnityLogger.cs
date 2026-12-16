using System;
using TyrAds.Data;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Logger
{
    /// <summary>
    /// Writes SDK logs to the Unity console and publishes them to <see cref="TyrSDKLogs.LogReceived" />. In the Editor,
    /// console lines use rich-text colors and exceptions are also logged as exceptions; on devices console lines are
    /// plain text and include the exception stack trace, because logcat and Xcode do not render rich text.
    /// When <see cref="IsConsoleOutputEnabled" /> is false, nothing is written to the console, but entries are still
    /// published.
    /// </summary>
    internal sealed class TyrUnityLogger : ITyrLogger
    {
        private const string DomainPrefix = "[TyrAds]";

        private readonly ILogger _unityLogger;

        public TyrLogLevels LogLevel { get; set; }
        public bool IsConsoleOutputEnabled { get; set; } = true;

        internal bool UseRichText { get; set; } = Application.isEditor;

        bool ITyrLogger.IsTraceEnabled { get; set; } = false;

        public TyrUnityLogger(
            TyrLogLevels level = TyrLogLevels.Warning | TyrLogLevels.Error,
            ILogHandler downstreamHandler = null)
        {
            LogLevel = level;
            _unityLogger = new UnityEngine.Logger(downstreamHandler ?? Debug.unityLogger.logHandler);
        }

        public void Log(
            TyrLogLevels level,
            string message,
            string tag,
            CallerInfo callerInfo = default)
        {
            if (!IsEnabled(level))
            {
                return;
            }

            WriteToConsole(level, message, tag, callerInfo);

            Publish(
                level,
                message,
                tag,
                TyrLogSource.Managed,
                null,
                null);
        }

        public void Log(
            TyrLogLevels level,
            SanitizedLogPayload payload,
            string tag,
            CallerInfo callerInfo = default)
        {
            if (!IsEnabled(level))
            {
                return;
            }

            string message = payload.Build();

            WriteToConsole(level, message, tag, callerInfo);

            Publish(
                level,
                message,
                tag,
                TyrLogSource.Managed,
                null,
                null);
        }

        public void Exception(
            string message,
            Exception exception,
            string tag,
            CallerInfo callerInfo = default)
        {
            if (!IsEnabled(TyrLogLevels.Error))
            {
                return;
            }

            string details = UseRichText ? exception?.Message : exception?.ToString();
            string consoleMessage = string.IsNullOrEmpty(details) ? message : $"{message}\n{details}";

            WriteToConsole(TyrLogLevels.Error, consoleMessage, tag, callerInfo);

            if (IsConsoleOutputEnabled && UseRichText && exception != null)
            {
                _unityLogger.LogException(exception);
            }

            Publish(
                TyrLogLevels.Error,
                message,
                tag,
                TyrLogSource.Managed,
                null,
                exception?.ToString());
        }

        public void LogNative(
            TyrLogLevels level,
            string nativeTag,
            string message,
            DateTime timestampUtc)
        {
            if (!IsEnabled(level))
            {
                return;
            }

            string text = string.IsNullOrEmpty(nativeTag) ? message : $"{nativeTag}: {message}";

            WriteToConsole(level, text, LogTag.Native, default);

            Publish(
                level,
                text,
                LogTag.Native,
                TyrLogSource.Native,
                timestampUtc,
                null);
        }

        private bool IsEnabled(TyrLogLevels level)
        {
            return (LogLevel & level) != 0;
        }

        private void WriteToConsole(
            TyrLogLevels level,
            string message,
            string tag,
            CallerInfo callerInfo)
        {
            if (!IsConsoleOutputEnabled)
            {
                return;
            }

            LogType? logType = ToLogType(level);

            if (logType.HasValue)
            {
                _unityLogger.Log(logType.Value, Format(level, message, tag, callerInfo, UseRichText));
            }
        }

        private void Publish(
            TyrLogLevels level,
            string message,
            string tag,
            TyrLogSource source,
            DateTime? timestampUtc,
            string exceptionSummary)
        {
            if (!LogEventDispatcher.HasSubscribers)
            {
                return;
            }

            TyrLogEntry entry = new(
                level,
                tag,
                message,
                timestampUtc ?? DateTime.UtcNow,
                source,
                exceptionSummary);

            LogEventDispatcher.Publish(entry);
        }

        private static LogType? ToLogType(TyrLogLevels level)
        {
            return level switch
            {
                TyrLogLevels.Verbose => LogType.Log,
                TyrLogLevels.Debug => LogType.Log,
                TyrLogLevels.Info => LogType.Log,
                TyrLogLevels.Warning => LogType.Warning,
                TyrLogLevels.Error => LogType.Error,
                _ => null,
            };
        }

        private static string Format(
            TyrLogLevels level,
            string message,
            string tag,
            CallerInfo callerInfo,
            bool richText)
        {
            string formattedTag = string.IsNullOrEmpty(tag) ? string.Empty : $"[{tag}]";
            string text = $"{DomainPrefix}[{level}]{formattedTag} {message}";
            string body = richText ? $"<color={GetColor(level)}>{text}</color>" : text;

            if (!callerInfo.IsEmpty)
            {
                body = $"{body}  {callerInfo.Build(richText)}";
            }

            return body;
        }

        private static string GetColor(TyrLogLevels level)
        {
            return level switch
            {
                TyrLogLevels.Verbose => "#999999",
                TyrLogLevels.Debug => "#9CA3AF",
                TyrLogLevels.Info => "#738C80",
                TyrLogLevels.Warning => "#FFC226",
                TyrLogLevels.Error => "#FF5959",
                _ => "#D2D2D2",
            };
        }
    }
}
