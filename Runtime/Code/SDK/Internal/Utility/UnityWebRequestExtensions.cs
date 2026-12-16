using System.Threading;
using System.Threading.Tasks;
using UnityEngine.Networking;

namespace TyrAds.Internal.Utility
{
    internal static class UnityWebRequestExtensions
    {
        public static async Task<UnityWebRequest> SendWebRequestAsync(
            this UnityWebRequest request,
            CancellationToken cancellationToken)
        {
            UnityWebRequestAsyncOperation operation = request.SendWebRequest();

            while (!operation.isDone)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    request.Abort();
                    cancellationToken.ThrowIfCancellationRequested();
                }

                await Task.Yield();
            }

            return request;
        }
    }
}
