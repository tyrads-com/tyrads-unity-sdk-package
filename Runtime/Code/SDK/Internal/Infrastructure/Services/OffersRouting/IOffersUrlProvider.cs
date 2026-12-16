using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.OffersRouting
{
    internal interface IOffersUrlProvider
    {
        string BuildDeepLinkUrl(OffersRoutingData offersData);
    }
}
