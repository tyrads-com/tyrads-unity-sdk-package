namespace TyrAds.Data
{
    public sealed class TyradsMediaSourceInfo
    {
        public string Sub1 { get; }
        public string Sub2 { get; }
        public string Sub3 { get; }
        public string Sub4 { get; }
        public string Sub5 { get; }

        public string MediaSourceName { get; }
        public string MediaSourceId { get; }
        public string MediaSubSourceId { get; }
        public bool? Incentivized { get; }

        public string MediaAdsetName { get; }
        public string MediaAdsetId { get; }
        public string MediaCreativeName { get; }
        public string MediaCreativeId { get; }
        public string MediaCampaignName { get; }

        public TyradsMediaSourceInfo(
            string mediaSourceName,
            string mediaCampaignName = null,
            string mediaSourceId = null,
            string mediaSubSourceId = null,
            bool? incentivized = null,
            string mediaAdsetName = null,
            string mediaAdsetId = null,
            string mediaCreativeName = null,
            string mediaCreativeId = null,
            string sub1 = null,
            string sub2 = null,
            string sub3 = null,
            string sub4 = null,
            string sub5 = null)
        {
            MediaSourceName = mediaSourceName;
            MediaCampaignName = mediaCampaignName;
            MediaSourceId = mediaSourceId;
            MediaSubSourceId = mediaSubSourceId;
            Incentivized = incentivized;
            MediaAdsetName = mediaAdsetName;
            MediaAdsetId = mediaAdsetId;
            MediaCreativeName = mediaCreativeName;
            MediaCreativeId = mediaCreativeId;
            Sub1 = sub1;
            Sub2 = sub2;
            Sub3 = sub3;
            Sub4 = sub4;
            Sub5 = sub5;
        }
    }
}
