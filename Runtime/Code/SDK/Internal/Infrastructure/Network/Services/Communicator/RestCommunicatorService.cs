using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Encryptor;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Connector;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Network.Services.Communicator
{
    internal sealed class RestCommunicatorService : IRestCommunicatorService
    {
        private readonly IRestConnector _connector;
        private readonly uint _serviceRequestsDefaultTimeoutMs;

        public string BaseEndpoint { get; }

        public RestCommunicatorService(
            string baseEndpoint,
            IPayloadEncryptorProvider payloadEncryptorProvider,
            uint serviceRequestsDefaultTimeoutMs = 0)
            : this(baseEndpoint, new WebRequestConnector(payloadEncryptorProvider), serviceRequestsDefaultTimeoutMs)
        {
        }

        internal RestCommunicatorService(
            string baseEndpoint,
            IRestConnector connector,
            uint serviceRequestsDefaultTimeoutMs = 0)
        {
            BaseEndpoint = baseEndpoint;
            _serviceRequestsDefaultTimeoutMs = serviceRequestsDefaultTimeoutMs;
            _connector = connector;
        }

        public async Task<ResponseStatusCode> SendMessageAsync<TRequest>(
            TRequest request,
            CancellationToken cancellationToken)
            where TRequest : IRequest
        {
            RestMessageProperties properties = GenerateMessageProperties(request);

            RawResponseResult result = await _connector.SendMessageAsync(properties, cancellationToken);

            TyrLog.LogWithPayload(
                TyrLogLevels.Debug,
                new SanitizedLogPayload($"Response result {result.StatusCode}", properties.Endpoint),
                LogTag.Network);

            if (TyrLog.IsTraceEnabled)
            {
                TyrLog.Debug($"Raw response result:  {result.Response}", LogTag.Network);
            }

            return result.StatusCode;
        }

        public async Task<ResponseResult<TResponse>> SendMessageAsync<TRequest, TResponse>(
            TRequest request,
            bool useCustomDeserializer,
            CancellationToken cancellationToken,
            bool allowRetry = false)
            where TRequest : IRequest
            where TResponse : class
        {
            ResponseResult<TResponse> result;

            for (int attempt = 1;; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();

                result = await SendMessageOnceAsync<TRequest, TResponse>(
                    request,
                    useCustomDeserializer,
                    cancellationToken);

                bool canRetry = allowRetry &&
                    attempt < TyrConstants.Common.RetryMaxAttempts &&
                    result.StatusCode.IsRetryable();

                if (!canRetry)
                {
                    return result;
                }

                TyrLog.Warning(
                    $"Request failed with retryable status {result.StatusCode}, retrying (attempt {attempt + 1}/{TyrConstants.Common.RetryMaxAttempts})",
                    LogTag.Network);

                await Task.Delay(TimeSpan.FromSeconds(TyrConstants.Common.RetryDelaySeconds), cancellationToken);
            }
        }

        public void Dispose()
        {
            _connector?.Dispose();
        }

        private async Task<ResponseResult<TResponse>> SendMessageOnceAsync<TRequest, TResponse>(
            TRequest request,
            bool useCustomDeserializer,
            CancellationToken cancellationToken)
            where TRequest : IRequest
            where TResponse : class
        {
            RestMessageProperties properties = GenerateMessageProperties(request);

            RawResponseResult result = await _connector.SendMessageAsync(properties, cancellationToken);
            bool hasContent = result.Response.Length > 0;

            if (!hasContent)
            {
                return new ResponseResult<TResponse>(result.StatusCode, null, string.Empty);
            }

            TyrLog.LogWithPayload(
                TyrLogLevels.Debug,
                new SanitizedLogPayload($"Response result {result.StatusCode}", properties.Endpoint),
                LogTag.Network);

            if (TyrLog.IsTraceEnabled)
            {
                TyrLog.Debug(result.Response, LogTag.Network);
            }

            TResponse response = JsonConverter.FromJson<TResponse>(
                result.Response,
                useCustomDeserializer,
                out string errorReason,
                out bool isParsingError);

            if (response != null)
            {
                return new ResponseResult<TResponse>(result.StatusCode, response, result.ErrorMessage);
            }

            TyrLog.LogWithPayload(
                TyrLogLevels.Error,
                new SanitizedLogPayload($"Failed to parse response: {errorReason}", properties.Endpoint),
                LogTag.Network);

            ResponseStatusCode parsingStatusCode = isParsingError
                ? ResponseStatusCode.ResponseParsingError
                : ResponseStatusCode.ResponseSchemaError;

            return new ResponseResult<TResponse>(parsingStatusCode, null, errorReason);
        }

        private string GetEndpoint<TRequest>(TRequest request)
            where TRequest : IRequest
        {
            return $"{BaseEndpoint}{request.GetPopulatedPath()}";
        }

        private RestMessageProperties GenerateMessageProperties<TRequest>(TRequest request)
            where TRequest : IRequest
        {
            string endpoint = GetEndpoint(request);
            string body = SerializeBody(request);
            string method = request.GetRequestType().ToString().ToUpperInvariant();
            Dictionary<string, string> headers = request.GetHeaders();
            RestMessageProperties properties = new(endpoint, method, body, headers, GetTimeout());

            return properties;
        }

        private string SerializeBody<TRequest>(TRequest request)
            where TRequest : IRequest
        {
            object requestBody = request.GetBody();
            string body = requestBody as string ?? JsonUtility.ToJson(requestBody);

            body = body != TyrConstants.Common.EmptyJson ? body : null;

            return body;
        }

        private uint GetTimeout()
        {
            return _serviceRequestsDefaultTimeoutMs == 0
                ? NetworkConstants.BuildInDefaultTimeoutMilliSeconds
                : _serviceRequestsDefaultTimeoutMs;
        }
    }
}
