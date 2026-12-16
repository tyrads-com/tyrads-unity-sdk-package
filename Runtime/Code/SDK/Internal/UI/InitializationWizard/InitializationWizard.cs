using System;
using System.Collections;
using TyrAds.Internal.Infrastructure.Services.Session;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using TyrAds.Internal.UI.CommonComponents;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds.Internal.UI.InitializationWizard
{
    internal class InitializationWizard : MonoBehaviour, IInitializationWizard
    {
        [SerializeField] private AgreementsScreen agreementsScreen;
        [SerializeField] private PermitConsentUsageStatsScreen permitConsentUsageStatsScreen;
        [SerializeField] private ColorApplier colorApplier;

        private ISessionProvider _sessionProvider;
        private IStaticDataService _staticDataService;

        private void OnDestroy()
        {
            agreementsScreen.Rejected -= OnRejected;
            agreementsScreen.Accepted -= OnPrivacyPolicyAccepted;
            permitConsentUsageStatsScreen.Rejected -= OnRejected;
            permitConsentUsageStatsScreen.UsageStatsPermissionRequested -= OnUsageStatsPermissionRequested;
        }

        public event Action InitializationCompleted;
        public event Action UsageStatsPermissionRequested;
        public event Action Rejected;

        public void Initialize(IStaticDataService staticDataService, ISessionProvider sessionProvider)
        {
            _staticDataService = staticDataService;
            _sessionProvider = sessionProvider;

            agreementsScreen.Initialize();
            permitConsentUsageStatsScreen.Initialize();

            agreementsScreen.Rejected += OnRejected;
            agreementsScreen.Accepted += OnPrivacyPolicyAccepted;
            permitConsentUsageStatsScreen.Rejected += OnRejected;
            permitConsentUsageStatsScreen.UsageStatsPermissionRequested += OnUsageStatsPermissionRequested;
        }

        public void ShowInitializationUI()
        {
            Color? mainColor = _sessionProvider.CurrentSession.MainColor;
            colorApplier.UpdatePremiumColor(mainColor);
            agreementsScreen.ApplyMainColor(mainColor);
            StartCoroutine(ShowInitializationUIRoutine());
        }

        public void PermitConsentUsageStatsGranted()
        {
            if (permitConsentUsageStatsScreen.gameObject.activeInHierarchy)
            {
                ShowInitializationUI();
            }
        }

        public void Dispose()
        {
            Destroy(gameObject);
        }

        private void Hide()
        {
            agreementsScreen.gameObject.SetActive(false);
            permitConsentUsageStatsScreen.gameObject.SetActive(false);
        }

        private IEnumerator ShowInitializationUIRoutine()
        {
            if (!_staticDataService.IsPrivacyPolicyAccepted && _staticDataService.IsPrivacyPolicyPageEnabled)
            {
                agreementsScreen.Show();

                yield break;
            }

            if (_staticDataService.IsUsageStatsPermitAccessEnabled)
            {
                if (!_staticDataService.IsUsageStatsAccessGranted)
                {
                    permitConsentUsageStatsScreen.Show();
                    agreementsScreen.Hide();
                    yield break;
                }

                yield return new WaitForSeconds(0.5f);

                permitConsentUsageStatsScreen.SwitchToPermissionGrantedState();
                yield return new WaitForSeconds(0.5f);
            }

            OnInitializationCompleted();
        }

        private void OnPrivacyPolicyAccepted()
        {
            _staticDataService.IsPrivacyPolicyAccepted = true;

            ShowInitializationUI();
        }

        private void OnInitializationCompleted()
        {
            InitializationCompleted.TryToCall();
            Hide();
        }

        private void OnUsageStatsPermissionRequested()
        {
            UsageStatsPermissionRequested.TryToCall();
        }

        private void OnRejected()
        {
            Hide();
            Rejected.TryToCall();
        }
    }
}
