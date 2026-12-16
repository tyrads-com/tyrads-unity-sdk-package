using System;

namespace TyrAds.Internal.Infrastructure.Services.OrientationObserver
{
    internal interface IOrientationService : IService
    {
        event Action OrientationUpdated;

        public bool IsPortraitMode { get; }
    }
}
