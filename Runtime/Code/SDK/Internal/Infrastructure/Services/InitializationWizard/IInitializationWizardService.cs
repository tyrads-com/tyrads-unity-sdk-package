using System.Threading.Tasks;

namespace TyrAds.Internal.Infrastructure.Services.InitializationWizard
{
    internal interface IInitializationWizardService : IService
    {
        Task<bool> ValidateInitializationWizardCompletedAsync();
    }
}
