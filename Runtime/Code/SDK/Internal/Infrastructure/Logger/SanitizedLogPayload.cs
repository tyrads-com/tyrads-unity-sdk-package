namespace TyrAds.Internal.Infrastructure.Logger
{
    internal readonly struct SanitizedLogPayload
    {
        private readonly string _message;
        private readonly string _rawUrl;

        public SanitizedLogPayload(string message, string rawUrl)
        {
            _message = message;
            _rawUrl = rawUrl;
        }

        public string Build()
        {
            return string.IsNullOrEmpty(_rawUrl)
                ? _message
                : $"{_message} Url:{LogUtils.SanitiseUrl(_rawUrl)}";
        }
    }
}
