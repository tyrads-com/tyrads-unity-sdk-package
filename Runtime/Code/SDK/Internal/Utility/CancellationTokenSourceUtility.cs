using System.Threading;

namespace TyrAds.Internal.Utility
{
    internal static class CancellationTokenSourceUtility
    {
        public static void Release(CancellationTokenSource cancellationTokenSource)
        {
            if (cancellationTokenSource == null)
            {
                return;
            }

            cancellationTokenSource.Cancel();
            cancellationTokenSource.Dispose();
        }

        public static void ReleaseAndRenew(ref CancellationTokenSource cancellationTokenSource)
        {
            Release(cancellationTokenSource);

            cancellationTokenSource = new CancellationTokenSource();
        }

        public static void ReleaseAndNullify(ref CancellationTokenSource cancellationTokenSource)
        {
            Release(cancellationTokenSource);

            cancellationTokenSource = null;
        }
    }
}
