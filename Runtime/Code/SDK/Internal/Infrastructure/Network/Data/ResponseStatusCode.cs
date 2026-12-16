namespace TyrAds.Internal.Infrastructure.Network.Data
{
    internal enum ResponseStatusCode
    {
        Success = 0,
        GenericError = 1,
        ResponseParsingError = 2,
        ResponseSchemaError = 3,

        FallbackInformation = 10,
        FallbackClientError = 11,
        FallbackServerError = 12,

        AccessDeniedError = 20,
        NotFoundError = 21,
        TimeoutError = 22,
    }
}
