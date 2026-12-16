using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;

namespace TyrAds.Internal.Infrastructure.Services.Initialization
{
    internal interface IInitializeRequestBodyBuilder
    {
        InitializeRequestBody Build(
            LoginData loginData,
            PlatformInitializationData platformData,
            TyradsMediaSourceInfo mediaSourceInfo);
    }
}
