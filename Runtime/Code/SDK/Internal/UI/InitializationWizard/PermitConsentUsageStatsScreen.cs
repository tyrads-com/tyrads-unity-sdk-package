using System;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.InitializationWizard
{
    internal class PermitConsentUsageStatsScreen : BaseScreen
    {
        public event Action UsageStatsPermissionRequested;
        public event Action Rejected;

        [SerializeField] private Button toggleOn;
        [SerializeField] private Button toggleOff;
        [SerializeField] private Button closeBtn;

        private void OnEnable()
        {
            SwitchToDefaultState();
        }

        public void Initialize()
        {
            toggleOff.onClick.AddListener(OnRequestForPermission);
            closeBtn.onClick.AddListener(OnCloseBtnPressed);
        }

        public void SwitchToPermissionGrantedState()
        {
            toggleOn.gameObject.SetActive(true);
            toggleOff.gameObject.SetActive(false);
        }

        private void SwitchToDefaultState()
        {
            toggleOn.gameObject.SetActive(false);
            toggleOff.gameObject.SetActive(true);
        }

        private void OnRequestForPermission()
        {
            UsageStatsPermissionRequested.TryToCall();
        }

        private void OnCloseBtnPressed()
        {
            Rejected.TryToCall();
        }
    }
}
