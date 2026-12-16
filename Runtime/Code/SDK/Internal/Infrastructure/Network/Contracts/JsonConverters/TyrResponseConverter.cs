using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters
{
    internal sealed class TyrResponseConverter<T> : JsonConverterBase<TyrResponse<T>> where T : class
    {
        public override TyrResponse<T> Deserialize(Dictionary<string, object> root)
        {
            TyrResponse<T> response = new()
            {
                code = root.GetInt(nameof(response.code)),
                message = root.GetString(nameof(response.message)),
                data = root.Get<T>(nameof(response.data)),
            };

            return response;
        }
    }
}
