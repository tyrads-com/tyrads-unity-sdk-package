using System;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Services.TargetCampaigns.Data;

namespace TyrAds.Internal.Infrastructure.Services.TargetCampaigns
{
    internal interface ICampaignActivationService : IService
    {
        event Action CampaignActivationStatusChanged;

        (int CampainId, CampaignActivationStatus CampaignActivationStatus) CurrentCampaignActivationInformation { get; }

        Task<CampaignActivationStatus> ActivateCampaignAsync(int campaignId);
    }
}
