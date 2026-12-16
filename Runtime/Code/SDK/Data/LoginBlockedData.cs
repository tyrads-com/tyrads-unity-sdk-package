namespace TyrAds.Data
{
    public sealed class LoginBlockedData
    {
        public string AccessStatus { get; }
        public string MessageKey { get; }

        internal LoginBlockedData(string accessStatus, string messageKey)
        {
            AccessStatus = accessStatus;
            MessageKey = messageKey;
        }
    }
}
