using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Encryptor;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.Networking;

namespace TyrAds.Internal.Infrastructure.Network.Services.Connector
{
    internal sealed class WebRequestConnector : IRestConnector
    {
        private readonly StatusCodeWrapper _statusCodeWrapper = new();
        private readonly IPayloadEncryptorProvider _payloadEncryptorProvider;
        private readonly object _disposeLock = new();

        private CancellationTokenSource _disposeCancellationTokenSource = new();
        private bool _isDisposed;

        public WebRequestConnector(IPayloadEncryptorProvider payloadEncryptorProvider)
        {
            _payloadEncryptorProvider = payloadEncryptorProvider;
        }

        public async Task<RawResponseResult> SendMessageAsync(
            RestMessageProperties properties,
            CancellationToken cancellationToken)
        {
            try
            {
                TyrLog.LogWithPayload(
                    TyrLogLevels.Debug,
                    new SanitizedLogPayload($"Send request {properties.Method}. ", properties.Endpoint),
                    LogTag.Network);

                using CancellationTokenSource linkedCancellationTokenSource =
                    CreateLinkedCancellationTokenSource(cancellationToken);

                using UnityWebRequest request = CreateUnityWebRequest(properties);
                using UnityWebRequest response = await request.SendWebRequestAsync(linkedCancellationTokenSource.Token);
                string responseBody = response.downloadHandler.text ?? string.Empty;
                ResponseStatusCode statusCode = _statusCodeWrapper.GetStatusCode(response.error, response.responseCode);
                string errorMessage = string.Empty;

                if (statusCode != ResponseStatusCode.Success)
                {
                    TyrLog.Verbose($"Failed request info: {GetInfo(request, response)}", LogTag.Network);

                    TyrLog.LogWithPayload(
                        TyrLogLevels.Error,
                        new SanitizedLogPayload(
                            $"Failed to send request with error: {response.error}. For ",
                            response.url),
                        LogTag.Network);

                    errorMessage = responseBody.Contains("errorCode")
                        ? Regex.Replace(responseBody, @"[{}""]", string.Empty)
                        : response.error;
                }

                RawResponseResult result = new(statusCode, responseBody, errorMessage);

                return result;
            }
            catch (Exception ex)
            {
                TyrLog.Exception(
                    $"Request failed with status code {ResponseStatusCode.GenericError}, error: {ex.Message}",
                    ex,
                    LogTag.Network);

                return new RawResponseResult(
                    ResponseStatusCode.GenericError,
                    string.Empty,
                    "Network request failed with a generic error.");
            }
        }

        public void Dispose()
        {
            lock (_disposeLock)
            {
                if (_isDisposed)
                {
                    return;
                }

                _isDisposed = true;
                CancellationTokenSourceUtility.ReleaseAndNullify(ref _disposeCancellationTokenSource);
            }
        }

        private CancellationTokenSource CreateLinkedCancellationTokenSource(CancellationToken cancellationToken)
        {
            lock (_disposeLock)
            {
                if (!_isDisposed && _disposeCancellationTokenSource != null)
                {
                    return CancellationTokenSource.CreateLinkedTokenSource(
                        cancellationToken,
                        _disposeCancellationTokenSource.Token);
                }

                cancellationToken.ThrowIfCancellationRequested();
                throw new OperationCanceledException("Connector is disposed.");
            }
        }

        private UnityWebRequest CreateUnityWebRequest(RestMessageProperties properties)
        {
            UnityWebRequest request = new(properties.Endpoint, properties.Method);
            request.timeout = GetRequestTimeout(properties.TimeoutMs, request.timeout);
            request.downloadHandler = new DownloadHandlerBuffer();

            if (Debug.isDebugBuild)
            {
                request.certificateHandler = new NetworkCertificatesAcceptAllHandler();
                request.disposeCertificateHandlerOnDispose = true;
            }

            SetRequestHeaders(request, properties.Headers);
            SetRequestBody(request, properties);
            SetContentType(request);

            return request;
        }

        private void SetRequestBody(UnityWebRequest request, RestMessageProperties properties)
        {
            if (string.IsNullOrEmpty(properties.Body))
            {
                return;
            }

            string body = TryEncryptBody(request, properties);

            if (TyrLog.IsTraceEnabled)
            {
                TyrLog.Debug($"Request Body: {body}", LogTag.Network);
            }

            byte[] bytes = Encoding.UTF8.GetBytes(body);
            request.uploadHandler = new UploadHandlerRaw(bytes);
        }

        private string TryEncryptBody(UnityWebRequest request, RestMessageProperties properties)
        {
            IPayloadEncryptor payloadEncryptor = _payloadEncryptorProvider?.GetEncryptor();
            bool isEncrypted = payloadEncryptor != null && payloadEncryptor is not NullEncryptor;
            string body = properties.Body;
            string secureBasicMode = NetworkConstants.SecurePlainMode;

            if (isEncrypted)
            {
                body = payloadEncryptor.Encrypt(properties.Body) ??
                    throw new InvalidOperationException(
                        "Payload encryption failed. Request aborted to prevent sending unencrypted data with an encrypted-mode header.");

                secureBasicMode = NetworkConstants.SecureBasicMode;
            }

            request.SetRequestHeader(NetworkConstants.SecureModeHeader, secureBasicMode);

            return body;
        }

        private static void SetRequestHeaders(UnityWebRequest request, Dictionary<string, string> headers)
        {
            if (TyrLog.IsTraceEnabled)
            {
                TyrLog.Debug(
                    headers.Aggregate(
                        "Request Header: ",
                        (result, valuePair) => $"{result}|{valuePair.Key}: {valuePair.Value}"),
                    LogTag.Network);
            }

            foreach (KeyValuePair<string, string> header in headers)
            {
                request.SetRequestHeader(header.Key, header.Value);
            }
        }

        private static void SetContentType(UnityWebRequest request)
        {
            request.SetRequestHeader(NetworkConstants.ContentTypeHeader, NetworkConstants.JsonContentTypeValue);

            if (request.uploadHandler != null)
            {
                request.uploadHandler.contentType = NetworkConstants.JsonContentTypeValue;
            }
        }

        private static int GetRequestTimeout(uint timeout, int fallbackTimeout)
        {
            return timeout > 0
                ? ConvertToSeconds(timeout)
                : fallbackTimeout;
        }

        private static int ConvertToSeconds(uint milliseconds)
        {
            return checked((int)(milliseconds / TyrConstants.Common.MillisecondsInSecond));
        }

        private static string GetInfo(UnityWebRequest request, UnityWebRequest response)
        {
            Dictionary<string, string> responseHeaders = response.GetResponseHeaders();
            StringBuilder info = new();

            info.Append($", timeout={request.timeout}s");
            info.Append($", redirectLimit={request.redirectLimit}");
            info.Append($", responseCode={response.responseCode}");
            info.Append($", isDone={response.isDone}");
            info.Append($", uploadedBytes={response.uploadedBytes}");
            info.Append($", downloadedBytes={response.downloadedBytes}");
            info.Append($", hasUploadHandler={request.uploadHandler != null}");
            info.Append($", hasDownloadHandler={request.downloadHandler != null}");
            info.Append($", responseHeadersCount={responseHeaders?.Count ?? 0}");

            return info.ToString();
        }
    }
}
