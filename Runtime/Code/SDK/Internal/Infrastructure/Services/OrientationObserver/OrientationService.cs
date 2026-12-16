using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.OrientationObserver
{
    internal class OrientationService : IOrientationService
    {
        public event Action OrientationUpdated;

        private readonly CancellationTokenSource _observationCts = new();

        public ScreenOrientation ScreenOrientation { get; private set; } = ScreenOrientation.Portrait;
        public bool IsPortraitMode => ScreenOrientation == ScreenOrientation.Portrait;

        public OrientationService()
        {
            DoOrientationCheckAsync(_observationCts.Token).Forget();
        }

        public void Dispose()
        {
            CancellationTokenSourceUtility.Release(_observationCts);
        }

        private async Task DoOrientationCheckAsync(CancellationToken cancellationToken)
        {
            while (!cancellationToken.IsCancellationRequested)
            {
                ScreenOrientation newOrientation = Screen.orientation;

                if (Application.isEditor)
                {
                    newOrientation = Screen.height > Screen.width
                        ? ScreenOrientation.Portrait
                        : ScreenOrientation.LandscapeLeft;
                }

                if (ScreenOrientation != newOrientation)
                {
                    ScreenOrientation = newOrientation;
                    OrientationUpdated.TryToCall();
                }

                await Task.Yield();
            }
        }
    }
}
