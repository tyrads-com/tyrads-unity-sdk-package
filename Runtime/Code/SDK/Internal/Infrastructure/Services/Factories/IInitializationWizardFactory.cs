using TyrAds.Internal.UI.InitializationWizard;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.Factories
{
    internal interface IInitializationWizardFactory : IService
    {
        void SetRoot(Transform uiRoot);
        IInitializationWizard CreateInitializationWizard();
    }
}
