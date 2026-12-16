using System;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Logger
{
    internal interface ITyrLogger
    {
        TyrLogLevels LogLevel { get; set; }
        bool IsConsoleOutputEnabled { get; set; }
        bool IsTraceEnabled { get; internal set; }

        void Log(
            TyrLogLevels level,
            string message,
            string tag,
            CallerInfo callerInfo = default);

        void Log(
            TyrLogLevels level,
            SanitizedLogPayload payload,
            string tag,
            CallerInfo callerInfo = default);

        void Exception(
            string message,
            Exception exception,
            string tag,
            CallerInfo callerInfo = default);

        void LogNative(
            TyrLogLevels level,
            string nativeTag,
            string message,
            DateTime timestampUtc);
    }
}
