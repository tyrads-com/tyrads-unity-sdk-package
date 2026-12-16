using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns
{
    internal sealed class PayoutInfoConverter : JsonConverterBase<PayoutInfo>
    {
        public override PayoutInfo Deserialize(Dictionary<string, object> root)
        {
            return new PayoutInfo
            {
                currencyId = root.GetInt(nameof(PayoutInfo.currencyId)),
                currencyName = root.GetString(nameof(PayoutInfo.currencyName)),
                currencyIcon = root.GetString(nameof(PayoutInfo.currencyIcon)),
                currencyConversionRate = root.GetDouble(nameof(PayoutInfo.currencyConversionRate)),
                payoutAmountConverted = root.GetDouble(nameof(PayoutInfo.payoutAmountConverted)),
            };
        }
    }
}
