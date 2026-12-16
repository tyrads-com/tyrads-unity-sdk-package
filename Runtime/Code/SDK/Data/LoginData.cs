namespace TyrAds.Data
{
    public sealed class LoginData
    {
        public string UserId { get; }
        public TyradsUserInfo UserInfo { get; }
        public TyradsMediaSourceInfo MediaSourceInfo { get; }
        public TyradsEngagementInfo EngagementInfo { get; }

        public LoginData(
            string userId = "",
            TyradsUserInfo userInfo = null,
            TyradsMediaSourceInfo mediaSourceInfo = null,
            TyradsEngagementInfo engagementInfo = null)
        {
            UserId = userId;
            UserInfo = userInfo;
            MediaSourceInfo = mediaSourceInfo;
            EngagementInfo = engagementInfo;
        }
    }
}
