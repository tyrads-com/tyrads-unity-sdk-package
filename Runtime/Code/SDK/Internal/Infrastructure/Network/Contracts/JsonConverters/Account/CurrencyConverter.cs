using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Account
{
    internal sealed class CurrencyConverter : JsonConverterBase<Currency>
    {
        public override Currency Deserialize(Dictionary<string, object> root)
        {
            return new Currency
            {
                currencyId = root.GetInt(nameof(Currency.currencyId)),
                currencyIcon = root.GetString(nameof(Currency.currencyIcon)),
                currencyName = root.GetString(nameof(Currency.currencyName)),
            };
        }
    }
}
