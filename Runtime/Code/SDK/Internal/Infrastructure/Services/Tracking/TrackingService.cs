using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Tracking
{
    internal class TrackingService : ITrackingService
    {
        private readonly IEnvironmentService _environmentService;
        private readonly IApiHeadersProvider _apiHeadersProvider;

        private int[] _trackedPremiumCampaignsId = Array.Empty<int>();

        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public TrackingService(IEnvironmentService environmentService, IApiHeadersProvider apiHeadersProvider)
        {
            _environmentService = environmentService;
            _apiHeadersProvider = apiHeadersProvider;
        }

        public void SendTrackingEvent(string activity)
        {
            TrackingEventRequestBody body = new()
            {
                activity = activity,
            };

            SendUserActivityRequest(body);
        }

        public void SendCampaignActivatedTrackingEvent(string eventName, int campaignId)
        {
            TrackingEventRequestBody body = new()
            {
                activity = eventName,
                campaignId = campaignId,
            };

            SendUserActivityRequest(body);
        }

        public void SendPremiumCampaignShownTrackingEvent(int[] campaignsId)
        {
            if (campaignsId.Length == 0)
            {
                return;
            }

            if (IsPremiumCampaignsAlreadyTracked(campaignsId))
            {
                return;
            }

            _trackedPremiumCampaignsId = campaignsId;
            PremiumUserActivityInfo[] premiumCampaignItems = new PremiumUserActivityInfo[campaignsId.Length];

            for (int i = 0; i < campaignsId.Length; i++)
            {
                premiumCampaignItems[i] = new PremiumUserActivityInfo
                {
                    campaignId = campaignsId[i],
                    sequence = i,
                };
            }

            TrackingEventRequestBody body = new()
            {
                activity = TyrConstants.TrackingEvents.PremiumCampaignShown,
                premiumCampaignItems = premiumCampaignItems,
            };

            SendUserActivityRequest(body);
        }

        public void Dispose()
        {
        }

        private bool IsPremiumCampaignsAlreadyTracked(int[] campaignsId)
        {
            if (_trackedPremiumCampaignsId.Length != campaignsId.Length)
            {
                return false;
            }

            return campaignsId
                .Select(campaignId => _trackedPremiumCampaignsId.Contains(campaignId))
                .All(trackedCampaignId => trackedCampaignId);
        }

        private void SendUserActivityRequest(TrackingEventRequestBody body)
        {
            Dictionary<string, string> headers = _apiHeadersProvider.GetCommonApiHeaders();

            if (!headers.ContainsKey(NetworkConstants.APITokenHeader))
            {
                return;
            }

            UserActivitiesRequest request = new(body, headers);
            CommunicationService.SendMessageAsync(request, CancellationToken.None).Forget();
        }
    }
}
