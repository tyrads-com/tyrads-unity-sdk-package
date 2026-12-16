using System;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Logger
{
    /// <summary>
    /// Converts between the internal <see cref="TyrLogLevels" /> flags,
    /// android.util.Log priorities and the level names used by the native log payload.
    /// </summary>
    internal static class LogLevelMapper
    {
        public const int AndroidVerbose = 2;
        public const int AndroidDebug = 3;
        public const int AndroidInfo = 4;
        public const int AndroidWarn = 5;
        public const int AndroidError = 6;
        public const int AndroidForwardNothing = int.MaxValue;

        private static readonly TyrLogLevels[] _levelsInOrder =
        {
            TyrLogLevels.Verbose,
            TyrLogLevels.Debug,
            TyrLogLevels.Info,
            TyrLogLevels.Warning,
            TyrLogLevels.Error,
        };

        /// <summary>
        /// Returns the lowest android.util.Log priority to forward to Unity. Flags are not a threshold, so the native
        /// side forwards everything from the lowest enabled level and Unity drops the levels that are not enabled.
        /// </summary>
        public static int ToAndroidForwardPriority(TyrLogLevels flags)
        {
            return LowestEnabled(flags) switch
            {
                TyrLogLevels.Verbose => AndroidVerbose,
                TyrLogLevels.Debug => AndroidDebug,
                TyrLogLevels.Info => AndroidInfo,
                TyrLogLevels.Warning => AndroidWarn,
                TyrLogLevels.Error => AndroidError,
                _ => AndroidForwardNothing,
            };
        }

        public static TyrLogLevels LowestEnabled(TyrLogLevels flags)
        {
            foreach (TyrLogLevels level in _levelsInOrder)
            {
                if ((flags & level) != 0)
                {
                    return level;
                }
            }

            return TyrLogLevels.None;
        }

        /// <summary>Parses a native level name ("verbose" ... "error"). Unknown or missing names become Debug.</summary>
        public static TyrLogLevels FromName(string name)
        {
            if (string.Equals(name, "verbose", StringComparison.OrdinalIgnoreCase))
            {
                return TyrLogLevels.Verbose;
            }

            if (string.Equals(name, "info", StringComparison.OrdinalIgnoreCase))
            {
                return TyrLogLevels.Info;
            }

            if (string.Equals(name, "warning", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(name, "warn", StringComparison.OrdinalIgnoreCase))
            {
                return TyrLogLevels.Warning;
            }

            if (string.Equals(name, "error", StringComparison.OrdinalIgnoreCase))
            {
                return TyrLogLevels.Error;
            }

            return TyrLogLevels.Debug;
        }
    }
}
