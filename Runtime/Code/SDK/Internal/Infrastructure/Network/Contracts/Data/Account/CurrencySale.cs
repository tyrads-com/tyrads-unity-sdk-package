using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account
{
    [Serializable]
    internal class CurrencySale
    {
        public string name;
        public string dateStart;
        public string dateEnd;
        public float multiplier;
        public int remainingTimeSeconds;
    }
}
