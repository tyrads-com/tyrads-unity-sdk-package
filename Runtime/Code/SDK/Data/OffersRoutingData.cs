namespace TyrAds.Data
{
    public readonly struct OffersRoutingData
    {
        public readonly uint PlacementId;
        public readonly string Route;
        public readonly string CampaignId;

        public OffersRoutingData(uint placementId = 0, string route = null, string campaignId = null)
        {
            PlacementId = placementId;
            Route = route;
            CampaignId = campaignId;
        }

        public override string ToString()
        {
            return $"PlacementId={PlacementId}; Route={Route}; CampaignId={CampaignId};";
        }
    }
}
