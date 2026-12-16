using System;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.JsonSerializer;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters
{
    internal sealed class ArrayConverter<T> : JsonConverterBase<T[]> where T : class
    {
        public override T[] Deserialize(object raw)
        {
            if (raw is not IList<object> list)
            {
                return null;
            }

            int count = list.Count;
            T[] result = new T[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = JsonConverter.Deserialize<T>(list[i]);
            }

            return result;
        }

        public override T[] Deserialize(Dictionary<string, object> root)
        {
            return Array.Empty<T>();
        }
    }
}
