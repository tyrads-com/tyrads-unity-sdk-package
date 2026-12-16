using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TyrAds.Components;
using TyrAds.Data;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Demo
{
    public class TyrAdsDemo : MonoBehaviour
    {
        private const string DebugTag = "[" + nameof(TyrAdsDemo) + "]";
        private const string ErrorHeader = "Error";
        private const string InfoHeader = "Info";

        private static readonly Color _errorColorScheme = new(0.9f, 0.2f, 0.2f);
        private static readonly Color _infoColorScheme = new(0.2f, 0.6f, 0.9f);

        private readonly Dictionary<string, string> _availableLanguages = new()
        {
            { nameof(LanguageCode.English), LanguageCode.English },
            { nameof(LanguageCode.Spanish), LanguageCode.Spanish },
            { nameof(LanguageCode.Indonesian), LanguageCode.Indonesian },
            { nameof(LanguageCode.Japanese), LanguageCode.Japanese },
            { nameof(LanguageCode.Korean), LanguageCode.Korean },
            { nameof(LanguageCode.ChineseSimplified), LanguageCode.ChineseSimplified }
        };

        [SerializeField] private InputField userIdInput;
        [SerializeField] private SessionPanel sessionPanel;
        [SerializeField] private Button initializeButton;
        [SerializeField] private OffersByPlacementIdPanel offersByPlacementIdPanel;
        [SerializeField] private RoutingPanel routingPanel;
        [SerializeField] private Dropdown languageSelectionDropdown;
        [SerializeField] private UserInfoPanel userInfoPanel;
        [SerializeField] private MediaSourcePanel mediaSourceInfoPanel;
        [SerializeField] private EngagementPanel engagementPanel;
        [SerializeField] private ScreenOrientationPreferenceHandler screenOrientationPreferenceHandler;
        [SerializeField] private MessagePanel messagePanel;

        private void Start()
        {
            initializeButton.onClick.AddListener(OnInitialize);
            routingPanel.RouteClicked += OnShowOffersWithDeepLink;
            sessionPanel.OffersClicked += OnShowOffers;
            TyrSDKPlugin.Instance.OfferwallOpened += OnOfferwallOpened;
            TyrSDKPlugin.Instance.OfferwallClosed += OnOfferwallClosed;
            TyrSDKPlugin.Instance.OfferwallShowFailed += OnOfferwallShowFailed;

            DisableButtons();
            SetupDropdowns();

#if !TYR_DEMO_MANUAL_INIT
            string savedUserId = TyrSDKPlugin.Instance.GetUserId();

            if (!string.IsNullOrEmpty(savedUserId))
            {
                userIdInput.text = savedUserId;
            }

            _ = LoginUserAsync();
#endif
        }

        private void OnDestroy()
        {
            initializeButton.onClick.RemoveListener(OnInitialize);
            routingPanel.RouteClicked -= OnShowOffersWithDeepLink;
            sessionPanel.OffersClicked -= OnShowOffers;
            ITyrSDKPlugin iTyrSDKPlugin = TyrSDKPlugin.Instance;

            if (iTyrSDKPlugin == null)
            {
                return;
            }

            iTyrSDKPlugin.OfferwallOpened -= OnOfferwallOpened;
            iTyrSDKPlugin.OfferwallClosed -= OnOfferwallClosed;
            iTyrSDKPlugin.OfferwallShowFailed -= OnOfferwallShowFailed;
        }

        public async Task LoginUserAsync()
        {
            LoginData loginData = GetLoginData();
            LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);

            if (result.IsSuccessful)
            {
                string userId = TyrSDKPlugin.Instance.GetUserId();
                userIdInput.text = userId;
            }
            else if (result.BlockedData != null)
            {
                ShowErrorMessage(
                    $"{result.ErrorMessage}\nStatus: {result.BlockedData.AccessStatus}\nMessage: {result.BlockedData.MessageKey}");
            }
            else
            {
                ShowErrorMessage(result.ErrorMessage);
            }

            bool isUiInteractable = result.IsSuccessful || result.BlockedData != null;
            sessionPanel.SwitchButtonInteractability(isUiInteractable);
            routingPanel.SwitchButtonInteractability(isUiInteractable);
            offersByPlacementIdPanel.SwitchButtonInteractability(isUiInteractable);
            initializeButton.interactable = true;
        }

        private void SetupDropdowns()
        {
            SetupLanguagesDropdown();
            screenOrientationPreferenceHandler.SetupScreenOrientationDropdown();
        }

        private void SetupLanguagesDropdown()
        {
            languageSelectionDropdown.ClearOptions();
            List<string> languages = _availableLanguages.Keys.ToList();
            languageSelectionDropdown.AddOptions(languages);
            languageSelectionDropdown.onValueChanged.AddListener(OnSelectLanguage);
        }

        private void DisableButtons()
        {
            sessionPanel.SwitchButtonInteractability(false);
            routingPanel.SwitchButtonInteractability(false);
            offersByPlacementIdPanel.SwitchButtonInteractability(false);
            initializeButton.interactable = false;
        }

        private LoginData GetLoginData()
        {
            string userId = userIdInput.text.Trim();
            TyradsUserInfo userInfo = userInfoPanel?.GetTyradsUserInfo();
            TyradsMediaSourceInfo mediaInfo = mediaSourceInfoPanel?.GetTyradsMediaSourceInfo();
            TyradsEngagementInfo engagementInfo = engagementPanel?.GetTyradsEngagementInfo();

            return new LoginData(userId, userInfo, mediaInfo, engagementInfo);
        }

        private void ShowErrorMessage(string message)
        {
            messagePanel.SetMessage(message, ErrorHeader, _errorColorScheme);
        }

        private void ShowInfoMessage(string message)
        {
            messagePanel.SetMessage(message, InfoHeader, _infoColorScheme);
        }

        private void OnInitialize()
        {
            if (TyrSDKPlugin.Instance.IsInitialized)
            {
                TyrSDKPlugin.Instance.ClearUserData();
            }

            if (sessionPanel.GetSessionConfig().IsValid())
            {
                Debug.Log($"{DebugTag} Initializing TyrAds with session");

                TyrSDKPlugin.Instance.Init(
                    new InitConfig(
                        sessionPanel.GetSessionConfig(),
                        screenOrientationPreferenceHandler.OrientationPreference));
            }

            DisableButtons();
            _ = LoginUserAsync();
        }

        private void OnShowOffers()
        {
            OffersRoutingData offersRoutingData = new(sessionPanel.PlacementId);
            TyrSDKPlugin.Instance.ShowOffers(offersRoutingData);
        }

        private void OnShowOffersWithDeepLink((string Route, string CampaignId) routingData)
        {
            if (!TyrSDKPlugin.Instance.IsInitialized)
            {
                Debug.LogError($"{DebugTag} No registered sessions found");
                return;
            }

            OffersRoutingData offersRoutingData = new(
                sessionPanel.PlacementId,
                routingData.Route,
                routingData.CampaignId);

            TyrSDKPlugin.Instance.ShowOffers(offersRoutingData);
        }

        private void OnSelectLanguage(int index)
        {
            Dropdown.OptionData selectedLanguage = languageSelectionDropdown.options[index];

            if (_availableLanguages.TryGetValue(selectedLanguage.text, out string languageCode))
            {
                TyrSDKPlugin.Instance.SetLanguage(languageCode);
            }
        }

        private void OnOfferwallOpened()
        {
            ShowInfoMessage("Offerwall was opened.");
        }

        private void OnOfferwallClosed()
        {
            ShowInfoMessage("Offerwall was closed.");
        }

        private void OnOfferwallShowFailed(OfferwallFailReason reason)
        {
            ShowErrorMessage($"Offerwall failed to showing: {reason.ToString()}");
        }
    }
}
