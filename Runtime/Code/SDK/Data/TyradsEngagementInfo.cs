namespace TyrAds.Data
{
    public sealed class TyradsEngagementInfo
    {
        public int? EngagementId { get; }

        public TyradsEngagementInfo(int? engagementId)
        {
            EngagementId = engagementId;
        }
    }
}
