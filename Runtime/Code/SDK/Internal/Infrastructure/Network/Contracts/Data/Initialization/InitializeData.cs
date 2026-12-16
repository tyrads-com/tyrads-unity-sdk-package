using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization
{
    [Serializable]
    internal class InitializeData
    {
        public AppInfo appInfo;
        public AccountInfo accountInfo;
        public bool newRegisteredUser;
        public bool newRegisteredDevice;
        public string token;
        public string accessStatus;
        public string messageKey;
    }
}
