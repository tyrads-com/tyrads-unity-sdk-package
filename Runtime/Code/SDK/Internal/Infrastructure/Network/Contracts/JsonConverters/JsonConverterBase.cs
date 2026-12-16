using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters
{
    internal abstract class JsonConverterBase<T> : IJsonConverter<T>
    {
        public virtual T Deserialize(object root)
        {
            if (root is Dictionary<string, object> dictionary)
            {
                return Deserialize(dictionary);
            }

            TyrLog.Warning(
                $"{typeof(T).Name}: expected a JSON object root, got {root?.GetType().Name ?? "null"}",
                LogTag.Core);

            return default;
        }

        object IJsonConverter.Deserialize(object root)
        {
            return Deserialize(root);
        }

        public abstract T Deserialize(Dictionary<string, object> root);
    }
}
