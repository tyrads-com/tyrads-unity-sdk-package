using System;
using System.Collections.Generic;
using System.Text;
using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.Session;

namespace TyrAds.Internal.Infrastructure.Services.OffersRouting
{
    internal class OffersUrlBuilder : IOffersUrlProvider
    {
        private const string TokenParam = "token";
        private const string LanguageParam = "lang";
        private const string PlacementIdParam = "placementId";
        private const string RouteParam = "to";
        private const string VersionParam = "version";

        private readonly ISessionProvider _sessionProvider;
        private readonly IEnvironmentService _environmentService;
        private readonly ILocalizationProvider _localizationProvider;

        public OffersUrlBuilder(
            ISessionProvider sessionProvider,
            IEnvironmentService environmentService,
            ILocalizationProvider localizationProvider)
        {
            _sessionProvider = sessionProvider;
            _environmentService = environmentService;
            _localizationProvider = localizationProvider;
        }

        public string BuildDeepLinkUrl(OffersRoutingData offersData)
        {
            string route = string.IsNullOrEmpty(offersData.Route)
                ? TyradsDeepRoutes.Offers
                : offersData.Route;

            route = route.StartsWith("/") ? route : "/" + route;

            Dictionary<string, string> queryParams = new()
            {
                { TokenParam, _sessionProvider.CurrentSessionToken },
                { LanguageParam, _localizationProvider.CurrentLanguage },
            };

            if (!string.IsNullOrEmpty(_environmentService.BaseOffersVersion))
            {
                queryParams.Add(VersionParam, _environmentService.BaseOffersVersion);
            }

            if (offersData.PlacementId > 0)
            {
                queryParams.Add(PlacementIdParam, offersData.PlacementId.ToString());
            }

            queryParams.Add(
                RouteParam,
                string.IsNullOrEmpty(offersData.CampaignId)
                    ? route
                    : $"{route}/{offersData.CampaignId}");

            return Build(_environmentService.BaseOffersUri, queryParams);
        }

        private static string Build(string baseUrl, IReadOnlyDictionary<string, string> queryParams)
        {
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                TyrLog.Error("Base URL is null or empty.", LogTag.Routing);
                return string.Empty;
            }

            if (!Uri.TryCreate(baseUrl, UriKind.Absolute, out Uri baseUri))
            {
                TyrLog.LogWithPayload(
                    TyrLogLevels.Error,
                    new SanitizedLogPayload("Invalid base URL.", baseUrl),
                    LogTag.Routing);

                return string.Empty;
            }

            UriBuilder uriBuilder = new(baseUri)
            {
                Query = BuildQueryString(queryParams),
            };

            return uriBuilder.Uri.AbsoluteUri;
        }

        private static string BuildQueryString(IReadOnlyDictionary<string, string> parameters)
        {
            if (parameters == null || parameters.Count == 0)
            {
                return string.Empty;
            }

            StringBuilder sb = new();

            foreach (KeyValuePair<string, string> pair in parameters)
            {
                if (string.IsNullOrEmpty(pair.Key))
                {
                    continue;
                }

                if (sb.Length > 0)
                {
                    sb.Append('&');
                }

                sb.Append(Uri.EscapeDataString(pair.Key));
                sb.Append('=');
                sb.Append(Uri.EscapeDataString(pair.Value ?? string.Empty));
            }

            return sb.ToString();
        }
    }
}
