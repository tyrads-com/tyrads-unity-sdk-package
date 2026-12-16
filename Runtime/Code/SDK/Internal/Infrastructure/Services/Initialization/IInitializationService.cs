using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;

namespace TyrAds.Internal.Infrastructure.Services.Initialization
{
    internal interface IInitializationService
    {
        Task<LoginResult> InitializeAsync(LoginData loginData, CancellationToken cancellationToken);
    }
}
