namespace TyrAds.Internal.Infrastructure.Network.Data
{
    internal sealed class RawResponseResult
    {
        public readonly ResponseStatusCode StatusCode;
        public readonly string Response;
        public readonly string ErrorMessage;

        public RawResponseResult(ResponseStatusCode statusCode, string response, string errorMessage)
        {
            StatusCode = statusCode;
            Response = response;
            ErrorMessage = errorMessage;
        }
    }
}
