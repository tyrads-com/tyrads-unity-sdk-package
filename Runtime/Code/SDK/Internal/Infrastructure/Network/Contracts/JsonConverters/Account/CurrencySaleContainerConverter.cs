using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Account
{
    internal sealed class CurrencySaleContainerConverter : JsonConverterBase<CurrencySaleContainer>
    {
        public override CurrencySaleContainer Deserialize(Dictionary<string, object> root)
        {
            return new CurrencySaleContainer
            {
                CurrencySales = root.Get<CurrencySale>(nameof(CurrencySaleContainer.CurrencySales)),
            };
        }
    }
}
