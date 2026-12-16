using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Account
{
    internal sealed class CurrencySaleConverter : JsonConverterBase<CurrencySale>
    {
        public override CurrencySale Deserialize(Dictionary<string, object> root)
        {
            return new CurrencySale
            {
                name = root.GetString(nameof(CurrencySale.name)),
                dateStart = root.GetString(nameof(CurrencySale.dateStart)),
                dateEnd = root.GetString(nameof(CurrencySale.dateEnd)),
                multiplier = root.GetFloat(nameof(CurrencySale.multiplier)),
                remainingTimeSeconds = root.GetInt(nameof(CurrencySale.remainingTimeSeconds)),
            };
        }
    }
}
