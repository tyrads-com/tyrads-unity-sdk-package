namespace TyrAds.Internal.Infrastructure.Network.Data
{
    internal sealed class ResponseResult<TResponse>
    {
        public readonly ResponseStatusCode StatusCode;
        public readonly TResponse Response;
        public readonly string ErrorMessage;

        public ResponseResult(ResponseStatusCode statusCode, TResponse response)
        {
            StatusCode = statusCode;
            Response = response;
            ErrorMessage = string.Empty;
        }

        public ResponseResult(ResponseStatusCode statusCode, TResponse response, string errorMessage)
        {
            StatusCode = statusCode;
            Response = response;
            ErrorMessage = errorMessage;
        }
    }
}
