using System.Collections.Generic;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.Settings;

namespace TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider
{
    internal class ApiHeadersProvider : IApiHeadersProvider
    {
        private readonly IStaticDataService _staticDataService;
        private readonly ISessionProvider _sessionProvider;
        private readonly Dictionary<string, string> _baseHeaders;

        public ApiHeadersProvider(IStaticDataService staticDataService, ISessionProvider sessionProvider)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;

            _baseHeaders = new Dictionary<string, string>
            {
                { NetworkConstants.ContentTypeHeader, NetworkConstants.JsonContentTypeValue },
                { NetworkConstants.SDKPlatformHeader, TyrConstants.Common.SdkPlatformUnity },
                { NetworkConstants.SDKVersionHeader, TyrConstants.Sdk.SdkVersion },
            };
        }

        public Dictionary<string, string> GetDefaultApiHeaders(SessionConfig sessionConfig)
        {
            Dictionary<string, string> headers = new(_baseHeaders);
            TryAddHeader(headers, NetworkConstants.ApiKeyHeader, sessionConfig.ApiKey);
            TryAddHeader(headers, NetworkConstants.ApiSecretHeader, sessionConfig.ApiSecret);
            return headers;
        }

        public Dictionary<string, string> GetInitialApiHeaders(SessionConfig sessionConfig)
        {
            return GetInitialApiHeaders(sessionConfig.ApiKey, sessionConfig.ApiSecret);
        }

        public Dictionary<string, string> GetCommonApiHeaders()
        {
            SessionData sessionData = _sessionProvider.CurrentSession;
            Dictionary<string, string> headers = GetInitialApiHeaders(sessionData.ApiKey, sessionData.ApiSecret);
            TryAddHeader(headers, NetworkConstants.UserIdHeader, _staticDataService.UserId);
            TryAddHeader(headers, NetworkConstants.APITokenHeader, sessionData.ApiToken);
            return headers;
        }

        public void Dispose()
        {
        }

        private Dictionary<string, string> GetDefaultApiHeaders(string apiKey, string apiSecret)
        {
            Dictionary<string, string> headers = new(_baseHeaders);
            TryAddHeader(headers, NetworkConstants.ApiKeyHeader, apiKey);
            TryAddHeader(headers, NetworkConstants.ApiSecretHeader, apiSecret);
            return headers;
        }

        private Dictionary<string, string> GetInitialApiHeaders(string apiKey, string apiSecret)
        {
            Dictionary<string, string> headers = GetDefaultApiHeaders(apiKey, apiSecret);
            TryAddHeader(headers, NetworkConstants.PlayIntegrityHeader, _staticDataService.GoogleIntegrity);
            return headers;
        }

        private static void TryAddHeader(Dictionary<string, string> headers, string headerName, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                headers.Add(headerName, value);
            }
        }
    }
}
