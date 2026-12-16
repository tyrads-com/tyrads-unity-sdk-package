using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class PayoutInfo
    {
        public int currencyId;
        public string currencyName;
        public string currencyIcon;
        public double currencyConversionRate;
        public double payoutAmountConverted;
    }
}
