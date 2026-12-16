using System;
using UnityEngine;

namespace TyrAds.Data
{
    [Serializable]
    public sealed class SessionConfig
    {
        [SerializeField] private string apiKey;
        [SerializeField] private string apiSecret;
        [SerializeField] private string encryptionKey;

        public string ApiKey
        {
            get => apiKey;
            internal set => apiKey = value;
        }

        public string ApiSecret
        {
            get => apiSecret;
            internal set => apiSecret = value;
        }

        public string EncryptionKey
        {
            get => encryptionKey;
            internal set => encryptionKey = value;
        }

        public SessionConfig()
        {
        }

        public SessionConfig(string apiKey, string apiSecret, string encryptionKey = "")
        {
            this.apiKey = apiKey;
            this.apiSecret = apiSecret;
            this.encryptionKey = encryptionKey;
        }

        public bool IsValid()
        {
            return !(string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(apiSecret));
        }
    }
}
