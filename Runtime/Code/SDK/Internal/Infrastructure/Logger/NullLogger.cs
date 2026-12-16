using System;
using TyrAds.Data;
using UnityEngine.Scripting;

namespace TyrAds.Internal.Infrastructure.Logger
{
    [Preserve]
    internal class NullLogger : ITyrLogger
    {
        public static readonly NullLogger Instance = new();

        public TyrLogLevels LogLevel { get; set; } = TyrLogLevels.None;
        public bool IsConsoleOutputEnabled { get; set; }

        bool ITyrLogger.IsTraceEnabled { get; set; } = false;

        public void LogNative(
            TyrLogLevels level,
            string nativeTag,
            string message,
            DateTime timestampUtc)
        {
        }

        public void Log(
            TyrLogLevels level,
            string message,
            string tag,
            CallerInfo callerInfo = default)
        {
        }

        public void Log(
            TyrLogLevels level,
            SanitizedLogPayload payload,
            string tag,
            CallerInfo callerInfo = default)
        {
        }

        public void Exception(
            string message,
            Exception exception,
            string tag,
            CallerInfo callerInfo = default)
        {
        }
    }
}
