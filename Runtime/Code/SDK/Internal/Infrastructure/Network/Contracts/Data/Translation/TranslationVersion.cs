using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Translation
{
    [Serializable]
    internal sealed class TranslationVersion
    {
        public string id;
        public string code;
        public string name;
        public string sha256;
    }
}
