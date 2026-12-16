using System;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.UI.InitializationWizard.Components;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.InitializationWizard
{
    internal class AgreementsScreen : BaseScreen
    {
        public event Action Accepted;
        public event Action Rejected;

        [SerializeField] private Button acceptButton;
        [SerializeField] private Button rejectButton;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button privacyPolicyButton;
        [SerializeField] private ClickableAgreeText clickableAgreeText;

        private void OnDestroy()
        {
            acceptButton.onClick.RemoveListener(OnAcceptPressed);
            rejectButton.onClick.RemoveListener(OnRejectPressed);
            closeButton.onClick.RemoveListener(OnClosePreseed);
            privacyPolicyButton.onClick.RemoveListener(OnOpenPrivacyPolicy);
            clickableAgreeText.PrivacyClicked -= OnOpenPrivacyPolicy;
            clickableAgreeText.TermsClicked -= OnOpenTermsOfService;
        }

        public void Initialize()
        {
            acceptButton.onClick.AddListener(OnAcceptPressed);
            rejectButton.onClick.AddListener(OnRejectPressed);
            closeButton.onClick.AddListener(OnClosePreseed);
            privacyPolicyButton.onClick.AddListener(OnOpenPrivacyPolicy);
            clickableAgreeText.PrivacyClicked += OnOpenPrivacyPolicy;
            clickableAgreeText.TermsClicked += OnOpenTermsOfService;
        }

        public void ApplyMainColor(Color? mainColor)
        {
            if (!mainColor.HasValue)
            {
                return;
            }

            clickableAgreeText.ApplyMainColor(mainColor.Value);
        }

        private static void OnOpenPrivacyPolicy()
        {
            Application.OpenURL(NetworkConstants.PrivacyPolicy);
        }

        private static void OnOpenTermsOfService()
        {
            Application.OpenURL(NetworkConstants.TermsOfService);
        }

        private void OnClosePreseed()
        {
            Rejected.TryToCall();
        }

        private void OnRejectPressed()
        {
            Rejected.TryToCall();
        }

        private void OnAcceptPressed()
        {
            Accepted.TryToCall();
        }
    }
}
