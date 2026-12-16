using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.Connector;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.Services.CampaignsRefresher;
using TyrAds.Internal.Infrastructure.Services.TargetCampaigns.Data;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.TargetCampaigns
{
    internal class CampaignActivationService : ICampaignActivationService
    {
        private const int RedirectToBrowserDelayCompensation = 500;

        public event Action CampaignActivationStatusChanged;

        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly IEnvironmentService _environmentService;
        private readonly ICampaignsProvider _campaignsProvider;
        private readonly ITrackingService _trackingService;
        private readonly ICampaignsRefresherService _campaignsRefresherService;
        private readonly WebRequestConnector _s2SWebConnector = new(null);

        public (int CampainId, CampaignActivationStatus CampaignActivationStatus) CurrentCampaignActivationInformation
        {
            get;
            private set;
        }

        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public CampaignActivationService(
            IEnvironmentService environmentService,
            IApiHeadersProvider apiHeadersProvider,
            ICampaignsProvider campaignsProvider,
            ITrackingService trackingService,
            ICampaignsRefresherService campaignsRefresherService)
        {
            _apiHeadersProvider = apiHeadersProvider;
            _environmentService = environmentService;
            _campaignsProvider = campaignsProvider;
            _trackingService = trackingService;
            _campaignsRefresherService = campaignsRefresherService;
        }

        public void Dispose()
        {
            _s2SWebConnector.Dispose();
        }

        public async Task<CampaignActivationStatus> ActivateCampaignAsync(int campaignId)
        {
            ChangeCampaignActivationStatus(campaignId, CampaignActivationStatus.Started);
            CampaignActivationStatus activationStatus = await HandleCampaignActivationAsync(campaignId);
            ChangeCampaignActivationStatus(campaignId, activationStatus);
            _campaignsRefresherService.Refresh();

            return activationStatus;
        }

        private void ChangeCampaignActivationStatus(int campaignId, CampaignActivationStatus activationStatus)
        {
            CurrentCampaignActivationInformation = (campaignId, activationStatus);
            CampaignActivationStatusChanged?.TryToCall();
        }

        private async Task OpenOfferUrl(int campaignId, Campaign targetCampaign)
        {
            string trackingUrl = targetCampaign.validity is { isInstalled: true, }
                ? targetCampaign.app?.previewUrl
                : targetCampaign.tracking?.clickUrl;

            string trackingS2SClickUrl = targetCampaign.tracking?.s2sClickUrl;

            if (!string.IsNullOrEmpty(trackingS2SClickUrl))
            {
                RestMessageProperties messageProperties = new(
                    trackingS2SClickUrl,
                    nameof(HttpMethodType.Get).ToUpperInvariant(),
                    null,
                    null,
                    NetworkConstants.BuildInDefaultTimeoutMilliSeconds);

                RawResponseResult rawResponse = await _s2SWebConnector.SendMessageAsync(
                    messageProperties,
                    CancellationToken.None);

                if (rawResponse.StatusCode != ResponseStatusCode.Success)
                {
                    TyrLog.Error($"Failed to send s2s click url for campaign {campaignId}", LogTag.Campaign);
                    return;
                }
            }

            if (!string.IsNullOrEmpty(trackingUrl))
            {
                Application.OpenURL(trackingUrl);
                await Task.Delay(RedirectToBrowserDelayCompensation);
            }
        }

        private async Task<CampaignActivationStatus> HandleCampaignActivationAsync(int campaignId)
        {
            Campaign targetCampaign = _campaignsProvider.GetCampaignById(campaignId);

            if (targetCampaign == null)
            {
                TyrLog.Error($"Campaign with id {campaignId} not found", LogTag.Campaign);

                return CampaignActivationStatus.Failed;
            }

            Dictionary<string, string> headers = _apiHeadersProvider.GetCommonApiHeaders();
            ActivateCampaignRequest request = new(campaignId.ToString(), headers);

            ResponseResult<TyrResponse<CampaignActivated>> result =
                await CommunicationService.SendMessageAsync<ActivateCampaignRequest, TyrResponse<CampaignActivated>>(
                    request,
                    true,
                    CancellationToken.None);

            bool isActivated = result?.Response?.data?.isCampaignActivated ?? false;

            if (!isActivated)
            {
                TyrLog.Error($"Campaign with id {campaignId} not activated", LogTag.Campaign);

                return CampaignActivationStatus.Failed;
            }

            _trackingService.SendCampaignActivatedTrackingEvent(
                TyrConstants.TrackingEvents.CampaignActivated,
                campaignId);

            _trackingService.SendCampaignActivatedTrackingEvent(
                TyrConstants.TrackingEvents.PremiumCampaignClicked,
                campaignId);

            _campaignsProvider.RemoveCampaignById(campaignId);

            await OpenOfferUrl(campaignId, targetCampaign);

            return CampaignActivationStatus.Activated;
        }
    }
}
