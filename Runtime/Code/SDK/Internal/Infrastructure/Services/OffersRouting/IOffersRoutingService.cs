using System;
using System.Threading.Tasks;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.OffersRouting
{
    internal interface IOffersRoutingService : IService
    {
        event Action<OfferwallFailReason> OfferwallShowFailed;

        void OpenOffers(OffersRoutingData offersData = default);
        Task ActivateOfferAsync(int offerId);
        void OpenCampaignPreview(string url);
        void HandleDeepLink(string deepLink);
    }
}
