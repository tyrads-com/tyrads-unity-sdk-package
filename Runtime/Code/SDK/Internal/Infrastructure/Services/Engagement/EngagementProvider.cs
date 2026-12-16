using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Environment;
using TyrAds.Internal.Infrastructure.Network.Contracts;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;
using TyrAds.Internal.Infrastructure.Network.Services.HeadersProvider;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.Infrastructure.Services.Timer;
using TyrAds.Internal.Utility;

namespace TyrAds.Internal.Infrastructure.Services.Engagement
{
    internal class EngagementProvider : IEngagementProvider, IResettable
    {
        public event Action CurrencySalesUpdated;

        private readonly IEnvironmentService _environmentService;
        private readonly IApiHeadersProvider _apiHeadersProvider;
        private readonly ILocalizationProvider _localizationProvider;
        private readonly ITimerService _timerService;

        private CancellationTokenSource _cts;

        public CurrencySale CurrencySale { get; private set; }
        public TimeSpan SalesRemainingTime => _timerService.Remaining;

        private IRestCommunicatorService CommunicationService => _environmentService.GetCommunicator();

        public EngagementProvider(
            IEnvironmentService environmentService,
            IApiHeadersProvider apiHeadersProvider,
            ILocalizationProvider localizationProvider,
            ITimerService timerService)
        {
            _environmentService = environmentService;
            _apiHeadersProvider = apiHeadersProvider;
            _localizationProvider = localizationProvider;
            _timerService = timerService;

            _timerService.TimerFinished += OnCurrencySalesFinished;
        }

        public void Reset()
        {
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);
            _timerService.Stop();

            CurrencySale = null;
            CurrencySalesUpdated.TryToCall();
        }

        public async Task RefreshEngagementAsync()
        {
            CancellationTokenSourceUtility.ReleaseAndRenew(ref _cts);

            Dictionary<string, string> headers = _apiHeadersProvider.GetCommonApiHeaders();
            EngagementRequest request = new(_localizationProvider.CurrentLanguage, headers);

            ResponseResult<TyrResponse<CurrencySaleContainer>> response =
                await CommunicationService.SendMessageAsync<EngagementRequest, TyrResponse<CurrencySaleContainer>>(
                    request,
                    true,
                    _cts.Token);

            if (response.StatusCode == ResponseStatusCode.Success)
            {
                CurrencySale = response.Response?.data?.CurrencySales;
                CurrencySalesUpdated.TryToCall();
                TryRunSalesCountdown();
            }
        }

        public float GetCurrencySaleMultiplayer()
        {
            return CurrencySale?.multiplier ?? 0;
        }

        public void Dispose()
        {
            CancellationTokenSourceUtility.ReleaseAndNullify(ref _cts);
            _timerService.TimerFinished -= OnCurrencySalesFinished;
        }

        private void TryRunSalesCountdown()
        {
            if (CurrencySale is not { remainingTimeSeconds: > 0, })
            {
                _timerService.Stop();
                return;
            }

            _timerService.SetTimerDuration(CurrencySale.remainingTimeSeconds);
            _timerService.Start();
        }

        private void OnCurrencySalesFinished()
        {
            RefreshEngagementAsync().Forget();
        }
    }
}
