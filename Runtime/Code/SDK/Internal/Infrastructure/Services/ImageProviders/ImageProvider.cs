using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;

namespace TyrAds.Internal.Infrastructure.Services.ImageProviders
{
    internal class ImageProvider : IImageProvider
    {
        private readonly Dictionary<string, Task<Texture2D>> _inFlightRequests = new();
        private readonly Dictionary<string, Texture2D> _cache = new();
        private readonly uint _serviceRequestsDefaultTimeoutMs;

        private CancellationTokenSource _cancellationTokenSource = new();

        public ImageProvider(uint serviceRequestsDefaultTimeoutMs = 0)
        {
            _serviceRequestsDefaultTimeoutMs = serviceRequestsDefaultTimeoutMs;
        }

        public Task<Texture2D> LoadImageAsync(string url)
        {
            if (_cache.TryGetValue(url, out Texture2D cachedTexture))
            {
                return Task.FromResult(cachedTexture);
            }

            if (_inFlightRequests.TryGetValue(url, out Task<Texture2D> existingTask))
            {
                return existingTask;
            }

            Task<Texture2D> task = DownloadAndCacheImageAsync(url, _cancellationTokenSource.Token);
            _inFlightRequests[url] = task;

            return task;
        }

        public void Dispose()
        {
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cancellationTokenSource);
            _inFlightRequests.Clear();

            foreach (Texture2D texture in _cache.Values)
            {
                Object.Destroy(texture);
            }

            _cache.Clear();
        }

        private async Task<Texture2D> DownloadAndCacheImageAsync(string url, CancellationToken cancellationToken)
        {
            try
            {
                using UnityWebRequest request = UnityWebRequestTexture.GetTexture(url);
                request.timeout = (int)GetTimeout();

                _ = await request.SendWebRequestAsync(cancellationToken);

                if (request.result != UnityWebRequest.Result.Success)
                {
                    if (TyrLog.IsTraceEnabled)
                    {
                        TyrLog.Debug($"Failed to download texture from {url}", LogTag.Core);
                    }

                    throw new Exception($"Failed to download texture: {request.error}");
                }

                Texture2D texture = DownloadHandlerTexture.GetContent(request);
                _cache[url] = texture;

                return texture;
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Texture download failed: {ex.Message}", ex, LogTag.Core);

                return null;
            }
            finally
            {
                _inFlightRequests.Remove(url);
            }
        }

        private uint GetTimeout()
        {
            return _serviceRequestsDefaultTimeoutMs == 0
                ? NetworkConstants.BuildInDefaultTimeoutMilliSeconds
                : _serviceRequestsDefaultTimeoutMs;
        }
    }
}
