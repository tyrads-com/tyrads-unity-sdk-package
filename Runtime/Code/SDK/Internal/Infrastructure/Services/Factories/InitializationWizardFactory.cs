using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.UI.InitializationWizard;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.Factories
{
    internal class InitializationWizardFactory : IInitializationWizardFactory
    {
        private readonly IStaticDataService _staticDataService;
        private readonly ISessionProvider _sessionProvider;

        private Transform _uiRoot;

        public InitializationWizardFactory(IStaticDataService staticDataService, ISessionProvider sessionProvider)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;
        }

        public void SetRoot(Transform uiRoot)
        {
            _uiRoot = uiRoot;
        }

        public IInitializationWizard CreateInitializationWizard()
        {
            GameObject prefab = Resources.Load<GameObject>(AssetsPath.InitializationWizardPath);
            GameObject wizardObject = Object.Instantiate(prefab, _uiRoot);
            IInitializationWizard wizard = wizardObject.GetComponent<IInitializationWizard>();
            wizard.Initialize(_staticDataService, _sessionProvider);
            return wizard;
        }

        public void Dispose()
        {
        }
    }
}
