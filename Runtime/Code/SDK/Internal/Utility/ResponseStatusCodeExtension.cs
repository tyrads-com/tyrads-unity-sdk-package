using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Network.Data;

namespace TyrAds.Internal.Utility
{
    internal static class ResponseStatusCodeExtension
    {
        public static LoginErrorCode MapToLoginErrorCode(this ResponseStatusCode statusCode)
        {
            return statusCode switch
            {
                ResponseStatusCode.GenericError => LoginErrorCode.NetworkError,
                ResponseStatusCode.TimeoutError => LoginErrorCode.Timeout,
                ResponseStatusCode.AccessDeniedError => LoginErrorCode.AccessDenied,
                ResponseStatusCode.ResponseParsingError => LoginErrorCode.ResponseParsingError,
                ResponseStatusCode.ResponseSchemaError => LoginErrorCode.ResponseParsingError,
                ResponseStatusCode.FallbackServerError => LoginErrorCode.ServerError,
                _ => LoginErrorCode.RequestFailed,
            };
        }

        public static bool IsRetryable(this ResponseStatusCode statusCode)
        {
            return statusCode switch
            {
                ResponseStatusCode.GenericError => true,
                ResponseStatusCode.TimeoutError => true,
                ResponseStatusCode.ResponseParsingError => true,
                ResponseStatusCode.FallbackServerError => true,
                // A schema mismatch (well-formed JSON that a converter can't map, or a missing
                // converter registration) is a permanent condition — retrying the same request
                // will reproduce it, so it's deliberately excluded here unlike ResponseParsingError.
                ResponseStatusCode.ResponseSchemaError => false,
                _ => false,
            };
        }
    }
}
