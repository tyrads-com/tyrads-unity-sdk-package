using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;

namespace TyrAds.Internal.Infrastructure.Services.TargetCampaigns
{
    internal interface ICampaignsProvider : IService
    {
        event Action CampaignsUpdated;
        event Action ActiveCampaignsUpdated;

        Task RefreshCampaignsAsync();
        Campaign GetCampaignById(int id);
        IReadOnlyList<Campaign> GetTargetedCampaigns();
        IReadOnlyList<ActiveCampaign> GetActiveCampaignsByGroup(ActiveCampaignGroupType groupType);
        void RemoveCampaignById(int campaignId);
    }
}
