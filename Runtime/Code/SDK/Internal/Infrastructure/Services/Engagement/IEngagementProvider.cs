using System;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;

namespace TyrAds.Internal.Infrastructure.Services.Engagement
{
    internal interface IEngagementProvider : IService
    {
        event Action CurrencySalesUpdated;

        TimeSpan SalesRemainingTime { get; }
        CurrencySale CurrencySale { get; }

        Task RefreshEngagementAsync();
        float GetCurrencySaleMultiplayer();
    }
}
