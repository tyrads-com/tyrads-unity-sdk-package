using System;
using System.Collections.Generic;
using System.Linq;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Infrastructure.Network
{
    internal sealed class StatusCodeWrapper
    {
        private const string UnityWebRequestTimeoutError = "Request timeout";

        private static readonly Range _undefinedStatusRange = new(0, 0);
        private static readonly Range _successStatusRange = new(200, 299);
        private static readonly Range _fallbackInformationRange = new(300, 399);
        private static readonly Range _accessDeniedRange = new(400, 403);
        private static readonly Range _notFoundError = new(404, 404);
        private static readonly Range _fallbackClientRange = new(405, 499);
        private static readonly Range _fallbackServerRange = new(500, 599);

        private readonly Dictionary<Range, ResponseStatusCode> _statusCodeRanges = new()
        {
            { _successStatusRange, ResponseStatusCode.Success },
            { _fallbackInformationRange, ResponseStatusCode.FallbackInformation },
            { _fallbackClientRange, ResponseStatusCode.FallbackClientError },
            { _notFoundError, ResponseStatusCode.NotFoundError },
            { _fallbackServerRange, ResponseStatusCode.FallbackServerError },
            { _accessDeniedRange, ResponseStatusCode.AccessDeniedError },
        };

        public ResponseStatusCode GetStatusCode(string error, long code)
        {
            if (IsInRange(code, _successStatusRange) && error == UnityWebRequestTimeoutError)
            {
                return ResponseStatusCode.TimeoutError;
            }

            KeyValuePair<Range, ResponseStatusCode> statusMatchingPair =
                _statusCodeRanges.FirstOrDefault(kvp => IsInRange(code, kvp.Key));

            bool isCodeInAnyRange = !statusMatchingPair.Key.Equals(_undefinedStatusRange);

            return isCodeInAnyRange ? statusMatchingPair.Value : ResponseStatusCode.GenericError;
        }

        private static bool IsInRange(long value, Range range)
        {
            return value >= range.Start.Value && value <= range.End.Value;
        }
    }
}
