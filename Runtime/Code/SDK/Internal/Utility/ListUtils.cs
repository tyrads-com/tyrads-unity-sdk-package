using System;
using System.Collections.Generic;

namespace TyrAds.Internal.Utility
{
    internal static class ListUtils
    {
        public static void Shuffle<T>(this IList<T> source, Random rng = null)
        {
            rng ??= new Random();

            for (int i = source.Count - 1; i > 0; i--)
            {
                int j = rng.Next(0, i + 1);
                (source[i], source[j]) = (source[j], source[i]);
            }
        }
    }
}
