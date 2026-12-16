namespace TyrAds.Data
{
    public sealed class LoginResult
    {
        private const string BlockedUserMessage =
            "User access is blocked. The offerwall can still be opened to show the blocked page.";

        public bool IsSuccessful { get; }
        public LoginErrorCode ErrorCode { get; }
        public string ErrorMessage { get; }
        public LoginBlockedData BlockedData { get; }

        public LoginResult(bool isSuccessful)
        {
            IsSuccessful = isSuccessful;
            ErrorCode = LoginErrorCode.None;
            ErrorMessage = string.Empty;
        }

        public LoginResult(LoginErrorCode errorCode, string errorMessage = null)
        {
            IsSuccessful = false;
            ErrorCode = errorCode;
            string defaultMessage = GetMessage(errorCode);
            ErrorMessage = string.IsNullOrEmpty(errorMessage) ? defaultMessage : $"{defaultMessage} {errorMessage}";
        }

        internal LoginResult(LoginBlockedData blockedData)
        {
            IsSuccessful = false;
            ErrorCode = LoginErrorCode.AccessDenied;
            ErrorMessage = BlockedUserMessage;
            BlockedData = blockedData;
        }

        private static string GetMessage(LoginErrorCode errorCode)
        {
            return errorCode switch
            {
                LoginErrorCode.SdkNotInitialized => "SDK services wasn't initialized.",
                LoginErrorCode.MissingLoginData => "No login data was provided.",
                LoginErrorCode.MissingCredentials =>
                    "No credentials registered. Call Init() with a valid SessionConfig first.",
                LoginErrorCode.AlreadyInitialized => "SDK has already been initialized.",
                LoginErrorCode.RequestFailed => "Initialization request failed for an unrecognized reason.",
                LoginErrorCode.SessionRegistrationFailed => "Session registration failed after a successful request.",
                LoginErrorCode.NativePluginNotInitialized => "Native plugin failed to initialize.",
                LoginErrorCode.NetworkError => "Initialization request failed due to a network/transport error.",
                LoginErrorCode.Timeout => "Initialization request timed out.",
                LoginErrorCode.AccessDenied =>
                    "Initialization request was denied. Check API credentials and device attestation.",
                LoginErrorCode.ResponseParsingError => "Initialization response could not be parsed.",
                LoginErrorCode.ServerError => "Initialization request failed due to a server error.",
                _ => string.Empty,
            };
        }
    }
}
