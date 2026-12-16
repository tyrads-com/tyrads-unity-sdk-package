using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation
{
    [Serializable]
    internal sealed class TranslationRecord
    {
        public string id;
        public string[] key;
        public string value;
        public long vid;
    }
}
