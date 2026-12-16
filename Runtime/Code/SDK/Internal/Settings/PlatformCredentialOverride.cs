using System;
using TyrAds.Data;
using UnityEngine;

namespace TyrAds.Internal.Settings
{
    [Serializable]
    internal sealed class PlatformCredentialOverride
    {
        [SerializeField] private bool _isEnabled;
        [SerializeField] private SessionConfig _credential = new();

        public bool IsEnabled
        {
            get => _isEnabled;
            set => _isEnabled = value;
        }

        public SessionConfig Credential => _credential;

        public PlatformCredentialOverride()
        {
        }

        public PlatformCredentialOverride(bool isEnabled, SessionConfig credential)
        {
            _isEnabled = isEnabled;
            _credential = credential ?? new SessionConfig();
        }
    }
}
