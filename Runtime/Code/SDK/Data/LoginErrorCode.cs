namespace TyrAds.Data
{
    public enum LoginErrorCode
    {
        None = 0,
        SdkNotInitialized = 1,
        MissingLoginData = 2,
        MissingCredentials = 3,
        AlreadyInitialized = 4,
        RequestFailed = 5,
        SessionRegistrationFailed = 6,
        NativePluginNotInitialized = 7,
        NetworkError = 8,
        Timeout = 9,
        AccessDenied = 10,
        ResponseParsingError = 11,
        ServerError = 12,
    }
}
