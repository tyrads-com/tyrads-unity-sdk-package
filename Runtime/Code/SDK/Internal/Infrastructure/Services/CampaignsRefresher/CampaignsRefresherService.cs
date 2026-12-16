using TyrAds.Internal.Infrastructure.Services.Engagement;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.TargetCampaigns;

namespace TyrAds.Internal.Infrastructure.Services.CampaignsRefresher
{
    internal class CampaignsRefresherService : ICampaignsRefresherService
    {
        /*private readonly ISessionProvider _sessionProvider;
        private readonly ICampaignsProvider _campaignsProvider;
        private readonly IEngagementProvider _engagementProvider;*/

        public CampaignsRefresherService(
            ISessionProvider sessionProvider,
            ICampaignsProvider campaigns,
            IEngagementProvider engagement)
        {
            /*_sessionProvider = sessionProvider;
            _campaignsProvider = campaigns;
            _engagementProvider = engagement;*/
        }

        public void Refresh()
        {
            //Temporary disable refresh, because _campaignsProvider and _engagementProvider do not used anywhere 
            /*if (!_sessionProvider.IsInitialized)
            {
                return;
            }

            _campaignsProvider?.RefreshCampaignsAsync().Forget();
            _engagementProvider?.RefreshEngagementAsync().Forget();*/
        }
    }
}
