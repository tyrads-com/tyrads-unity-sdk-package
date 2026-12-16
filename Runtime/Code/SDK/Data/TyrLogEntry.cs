using System;
using System.Globalization;

namespace TyrAds.Data
{
    /// <summary>
    /// One SDK log line, as delivered by <see cref="TyrAds.TyrSDKLogs.LogReceived" />.
    /// The message is plain text and has already been sanitized: tokens and other secrets are redacted.
    /// </summary>
    public readonly struct TyrLogEntry
    {
        private const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.fff'Z'";

        public TyrLogLevels Level { get; }
        public string Tag { get; }
        public string Message { get; }
        public DateTime TimestampUtc { get; }
        public TyrLogSource Source { get; }
        public string ExceptionSummary { get; }

        internal TyrLogEntry(
            TyrLogLevels level,
            string tag,
            string message,
            DateTime timestampUtc,
            TyrLogSource source,
            string exceptionSummary)
        {
            Level = level;
            Tag = tag ?? string.Empty;
            Message = message ?? string.Empty;
            TimestampUtc = timestampUtc;
            Source = source;
            ExceptionSummary = exceptionSummary;
        }

        public override string ToString()
        {
            string timestamp = TimestampUtc.ToString(TimestampFormat, CultureInfo.InvariantCulture);
            string tag = string.IsNullOrEmpty(Tag) ? string.Empty : $"[{Tag}]";
            string line = $"{timestamp} [{Level}]{tag} {Message}";

            return string.IsNullOrEmpty(ExceptionSummary) ? line : $"{line}\n{ExceptionSummary}";
        }
    }
}
