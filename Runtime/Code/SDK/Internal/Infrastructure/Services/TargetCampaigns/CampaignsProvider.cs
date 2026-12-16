using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.TargetCampaigns
{
    internal class CampaignsProvider : ICampaignsProvider, IResettable
    {
        public event Action CampaignsUpdated;
        public event Action ActiveCampaignsUpdated;

        private readonly ActiveCampaignGroupType[] _supportedGroupTypes = Enum
            .GetValues(typeof(ActiveCampaignGroupType))
            .Cast<ActiveCampaignGroupType>()
            .Where(value => value != ActiveCampaignGroupType.Undefined)
            .ToArray();

        private readonly IEnvironmentService _environmentService;
        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly ILocalizationProvider _localizationProvider;

        private CancellationTokenSource _cts;

        private List<Campaign> TargetCampaigns { get; } = new();
        private Dictionary<ActiveCampaignGroupType, List<ActiveCampaign>> ActiveCampaigns { get; }
        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public CampaignsProvider(
            IEnvironmentService environmentService,
            IApiHeadersProvider apiHeadersProvider,
            ILocalizationProvider localizationProvider)
        {
            _environmentService = environmentService;
            _apiHeadersProvider = apiHeadersProvider;
            _localizationProvider = localizationProvider;

            ActiveCampaigns = CreateEmptyGroupsMap();
        }

        public void Reset()
        {
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);

            TargetCampaigns.Clear();

            foreach (List<ActiveCampaign> campaigns in ActiveCampaigns.Values)
            {
                campaigns.Clear();
            }

            CampaignsUpdated.TryToCall();
            ActiveCampaignsUpdated.TryToCall();
        }

        private void UpdateTargetCampaigns(ResponseResult<TyrResponse<Campaign[]>> result)
        {
            if (result.StatusCode != ResponseStatusCode.Success)
            {
                TyrLog.Error("Failed to update campaigns", LogTag.Campaign);
                return;
            }

            TargetCampaigns.Clear();
            Campaign[] campaigns = result.Response.data;
            TargetCampaigns.AddRange(campaigns);
            CampaignsUpdated.TryToCall();
        }

        private void UpdateActiveCampaigns(ResponseResult<TyrResponse<ActivatedCampaignGroup[]>> result)
        {
            if (result.StatusCode != ResponseStatusCode.Success)
            {
                TyrLog.Error("Failed to update active campaigns", LogTag.Campaign);
                return;
            }

            ActivatedCampaignGroup[] groups = result.Response.data;

            if (groups == null || groups.Length == 0)
            {
                return;
            }

            foreach (ActiveCampaignGroupType groupType in _supportedGroupTypes)
            {
                UpdateActiveCampaignsByGroup(groups, groupType);
            }

            ActiveCampaignsUpdated.TryToCall();
        }

        private void UpdateActiveCampaignsByGroup(ActivatedCampaignGroup[] groups, ActiveCampaignGroupType groupType)
        {
            if (!ActiveCampaigns.TryGetValue(groupType, out List<ActiveCampaign> campaignsListToUpdate))
            {
                return;
            }

            campaignsListToUpdate.Clear();

            ActivatedCampaignGroup specifiedGroup = Array.Find(
                groups,
                group => group.groupName == groupType.ToString());

            if (specifiedGroup == null)
            {
                return;
            }

            ActiveCampaign[] campaigns = specifiedGroup.campaigns;
            campaignsListToUpdate.AddRange(campaigns);
        }

        public async Task RefreshCampaignsAsync()
        {
            CancellationTokenSourceUtility.ReleaseAndRenew(ref _cts);

            string apiLanguage = _localizationProvider.CurrentLanguage;

            Task<ResponseResult<TyrResponse<Campaign[]>>> targetCampaignsTask =
                DoTargetCampaignsRequestAsync(apiLanguage);

            Task<ResponseResult<TyrResponse<ActivatedCampaignGroup[]>>> activatedCampaignsTask =
                DoActivatedCampaignsRequestAsync(apiLanguage);

            await Task.WhenAll(targetCampaignsTask, activatedCampaignsTask);

            UpdateTargetCampaigns(targetCampaignsTask.Result);
            UpdateActiveCampaigns(activatedCampaignsTask.Result);
        }

        public Campaign GetCampaignById(int id)
        {
            Campaign campaign = TargetCampaigns.Find(campaign => campaign.campaignId == id);

            return campaign;
        }

        public IReadOnlyList<Campaign> GetTargetedCampaigns()
        {
            return TargetCampaigns;
        }

        public IReadOnlyList<ActiveCampaign> GetActiveCampaignsByGroup(ActiveCampaignGroupType groupType)
        {
            return ActiveCampaigns.TryGetValue(groupType, out List<ActiveCampaign> campaigns)
                ? campaigns
                : Array.Empty<ActiveCampaign>();
        }

        public void RemoveCampaignById(int campaignId)
        {
            Campaign campaign = TargetCampaigns.Find(campaign => campaign.campaignId == campaignId);

            if (campaign == null)
            {
                TyrLog.Error($"No campaign with id {campaignId} to remove", LogTag.Campaign);
                return;
            }

            TargetCampaigns.Remove(campaign);
            CampaignsUpdated.TryToCall();
        }

        public void Dispose()
        {
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);
        }

        private async Task<ResponseResult<TyrResponse<ActivatedCampaignGroup[]>>> DoActivatedCampaignsRequestAsync(
            string apiLanguage)
        {
            ActivatedCampaignsRequest request = new(apiLanguage, _apiHeadersProvider.GetCommonApiHeaders());

            ResponseResult<TyrResponse<ActivatedCampaignGroup[]>> response =
                await CommunicationService
                    .SendMessageAsync<ActivatedCampaignsRequest, TyrResponse<ActivatedCampaignGroup[]>>(
                        request,
                        true,
                        _cts.Token);

            return response;
        }

        private async Task<ResponseResult<TyrResponse<Campaign[]>>> DoTargetCampaignsRequestAsync(string apiLanguage)
        {
            TargetCampaignsRequest request = new(apiLanguage, _apiHeadersProvider.GetCommonApiHeaders());

            ResponseResult<TyrResponse<Campaign[]>> response =
                await CommunicationService.SendMessageAsync<TargetCampaignsRequest, TyrResponse<Campaign[]>>(
                    request,
                    true,
                    _cts.Token);

            return response;
        }

        private Dictionary<ActiveCampaignGroupType, List<ActiveCampaign>> CreateEmptyGroupsMap()
        {
            Dictionary<ActiveCampaignGroupType, List<ActiveCampaign>> dict = new();

            foreach (ActiveCampaignGroupType group in _supportedGroupTypes)
            {
                dict[group] = new List<ActiveCampaign>(4);
            }

            return dict;
        }
    }
}
