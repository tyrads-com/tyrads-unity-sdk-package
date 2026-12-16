using System;

namespace TyrAds.Data
{
    [Flags]
    public enum TyrLogLevels
    {
        None = 0,
        Verbose = 1 << 0, // high-frequency trace (network bytes, frame ticks)
        Debug = 1 << 1, // developer diagnostics
        Info = 1 << 2, // normal operational events
        Warning = 1 << 3, // recoverable anomalies
        Error = 1 << 4, // failures that affect behaviour
    }
}
