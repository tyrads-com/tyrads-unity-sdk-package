using System;

namespace TyrAds.Internal.Infrastructure.PlatformPlugins.Data
{
    [Serializable]
    internal readonly struct AdvertisingId
    {
        public readonly string Id;
        public readonly string Type;

        public AdvertisingId(string id, string type)
        {
            Id = id;
            Type = type;
        }
    }
}
