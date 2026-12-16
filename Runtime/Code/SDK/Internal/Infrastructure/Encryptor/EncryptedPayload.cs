using System;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Encryptor
{
    [Serializable]
    internal class EncryptedPayload
    {
        public string val;
        public string vec;
        public string tag;

        public string ToJson()
        {
            return JsonUtility.ToJson(this);
        }
    }
}
