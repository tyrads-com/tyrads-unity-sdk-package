using System;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.InitializationWizard;
using TyrAds.Internal.Infrastructure.Services.TargetCampaigns;
using TyrAds.Internal.Infrastructure.Services.Tracking;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.OffersRouting
{
    internal class OffersRoutingService : IOffersRoutingService
    {
        public event Action<OfferwallFailReason> OfferwallShowFailed;

        private readonly IInitializationWizardService _initializationWizardService;
        private readonly ITrackingService _trackingService;
        private readonly INativePlugin _nativePlugin;
        private readonly ICampaignActivationService _campaignActivationService;
        private readonly IOffersUrlProvider _offersUrlProvider;

        public OffersRoutingService(
            IInitializationWizardService initializationWizardService,
            ITrackingService trackingService,
            INativePlugin nativePlugin,
            ICampaignActivationService campaignActivationService,
            IOffersUrlProvider offersUrlProvider)
        {
            _initializationWizardService = initializationWizardService;
            _trackingService = trackingService;
            _nativePlugin = nativePlugin;
            _campaignActivationService = campaignActivationService;
            _offersUrlProvider = offersUrlProvider;
        }

        public void OpenOffers(OffersRoutingData offersData = default)
        {
            string url = _offersUrlProvider.BuildDeepLinkUrl(offersData);
            OpenUrlAsync(url).Forget();
        }

        public async Task ActivateOfferAsync(int offerId)
        {
            bool isWizardSuccessful = await _initializationWizardService.ValidateInitializationWizardCompletedAsync();

            if (!isWizardSuccessful)
            {
                return;
            }

            await _campaignActivationService.ActivateCampaignAsync(offerId);
        }

        public void OpenCampaignPreview(string url)
        {
            Application.OpenURL(url);
        }

        public void HandleDeepLink(string deepLink)
        {
            if (string.IsNullOrEmpty(deepLink))
            {
                TyrLog.Verbose("No deep link provided, opening active offers.", LogTag.Routing);
                OpenOffers(new OffersRoutingData(route: TyradsDeepRoutes.ActiveOffers));
                return;
            }

            string normalizedPath = NormalizeDeepLink(deepLink);
            TyrLog.Verbose($"Normalized path: {normalizedPath}", LogTag.Routing);

            switch (normalizedPath)
            {
                case TyradsDeepRoutes.ActiveOffers:
                    OpenOffers(new OffersRoutingData(route: TyradsDeepRoutes.ActiveOffers));
                    break;
                case TyradsDeepRoutes.Offer:
                    OpenOffers(new OffersRoutingData(route: TyradsDeepRoutes.Offers));
                    break;
                default:
                {
                    Match match = Regex.Match(normalizedPath, @"^/offers/(\d+)$");

                    if (match.Success)
                    {
                        string campaignId = match.Groups[1].Value;
                        OpenOffers(new OffersRoutingData(route: TyradsDeepRoutes.Offer, campaignId: campaignId));
                    }
                    else
                    {
                        TyrLog.Verbose($"Unknown route '{normalizedPath}', falling back to offers.", LogTag.Routing);
                        OpenOffers(new OffersRoutingData(route: TyradsDeepRoutes.Offers));
                    }

                    break;
                }
            }
        }

        public void Dispose()
        {
        }

        private void TrackUrlOpened()
        {
            _trackingService.SendTrackingEvent(TyrConstants.TrackingEvents.Opened);
        }

        private async Task OpenUrlAsync(string url)
        {
            if (string.IsNullOrEmpty(url))
            {
                OfferwallShowFailed.TryToCall(OfferwallFailReason.InvalidConfiguration);
                return;
            }

            bool isWizardSuccessful = await _initializationWizardService.ValidateInitializationWizardCompletedAsync();

            if (!isWizardSuccessful)
            {
                OfferwallShowFailed.TryToCall(OfferwallFailReason.NotReady);
                return;
            }

            TyrLog.LogWithPayload(TyrLogLevels.Info, new SanitizedLogPayload("Open link ", url), LogTag.Routing);
            TrackUrlOpened();
            _nativePlugin.OpenWebView(url);
        }

        private static string NormalizeDeepLink(string deepLink)
        {
            string path = deepLink;

            if (path.StartsWith("tyrads://"))
            {
                path = path["tyrads://".Length..];
            }

            path = path.TrimStart('/');
            path = $"/{path}";
            path = path.TrimEnd('/');

            return path;
        }
    }
}
