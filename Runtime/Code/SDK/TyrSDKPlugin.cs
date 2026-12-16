using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;
using TyrAds.Internal;
using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.Initializer;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.Factories;
using TyrAds.Internal.Infrastructure.Services.ResetService;
using TyrAds.Internal.UI;
using TyrAds.Internal.Utility;
using UnityEngine;

namespace TyrAds
{
    /// <summary>
    /// Entry point of the TyrAds SDK. Add the TyrSDKPlugin prefab to your first scene; it persists across scene loads,
    /// and extra instances are destroyed. Call the SDK through <see cref="Instance" />.
    /// </summary>
    [DefaultExecutionOrder(-1100)]
    public class TyrSDKPlugin : MonoBehaviour, ITyrSDKPlugin
    {
        private static TyrSDKPlugin _instance;

        [SerializeField] private TyrUIManager uiManager;

        private ITyrSDKPluginController _tyrSDKPluginController;

        /// <summary>
        /// The SDK instance from the TyrSDKPlugin prefab. Use it in <c>Start</c> or later: it is set in the prefab's
        /// <c>Awake</c>, so it can still be null in other <c>Awake</c> methods. Null, with an error logged, when the
        /// prefab is not in the scene or has been destroyed.
        /// </summary>
        public static ITyrSDKPlugin Instance
        {
            get
            {
                if (_instance == null || _instance.Equals(null))
                {
                    TyrLog.Error(
                        "ITyrSDKPlugin Instance is not found in the scene or has been destroyed, please ensure that ITyrSDKPlugin prefab is instantiated. " +
                        "If you are using the ITyrSDKPlugin in the Awake() method, you should use the ITyrSDKPlugin in the Start() method instead.",
                        LogTag.Core);
                }

                return _instance;
            }
        }

        private ITyrSDKPluginController SDKPluginController
        {
            get
            {
                if (_tyrSDKPluginController != null)
                {
                    return _tyrSDKPluginController;
                }

                _tyrSDKPluginController = ServicesLocator.Container.Single<ITyrSDKPluginController>();

                return _tyrSDKPluginController;
            }
        }

        private void Awake()
        {
            try
            {
                if (_instance != null && _instance != this)
                {
                    TyrLog.Debug(
                        "Detected multiple TyrSDK instances in the scene, destroying the newer instance.",
                        LogTag.Core);

                    DestroyImmediate(gameObject);
                    return;
                }

                if (transform.parent != null)
                {
                    transform.SetParent(null);
                }

                _instance = this;
                DontDestroyOnLoad(this);
                SubscribeToOfferwallEvents();
                SetupUI();
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"There was an error setting up the TyrSDK GameObject: {ex.Message}", ex, LogTag.Core);
            }
        }

        private void OnDestroy()
        {
            if (_instance != this)
            {
                return;
            }

            UnsubscribeFromOfferwallEvents();
            Bootstrapper.Reset();
            _instance = null;
        }

        private void OnApplicationFocus(bool hasFocus)
        {
            SDKPluginController?.HandleApplicationFocus(hasFocus);
        }

        /// <inheritdoc />
        public event Action OfferwallOpened;

        /// <inheritdoc />
        public event Action OfferwallClosed;

        /// <inheritdoc />
        public event Action<OfferwallFailReason> OfferwallShowFailed;

        /// <inheritdoc />
        public bool IsInitialized => SDKPluginController?.IsInitialized ?? false;

        /// <inheritdoc />
        public void Init(InitConfig initConfig)
        {
            SDKPluginController?.SetCredential(initConfig);
        }

        /// <inheritdoc />
        public Task<LoginResult> LoginUserAsync(LoginData loginData, CancellationToken cancellationToken = default)
        {
            return SDKPluginController?.LoginUserAsync(loginData, cancellationToken) ??
                Task.FromResult(
                    new LoginResult(
                        LoginErrorCode.SdkNotInitialized,
                        TyrAdsSDKPluginInitialization.LastBootstrapFailure));
        }

        /// <inheritdoc />
        public void ShowOffers(OffersRoutingData offersRoutingData = default)
        {
            SDKPluginController?.OpenWebView(offersRoutingData);
        }

        /// <inheritdoc />
        public void ClearUserData()
        {
            IServicesResetManager servicesResetManager = ServicesLocator.Container.Single<IServicesResetManager>();
            servicesResetManager?.Reset();
        }

        /// <inheritdoc />
        public string GetUserId()
        {
            return SDKPluginController?.UserId;
        }

        /// <inheritdoc />
        public void SetLanguage(string languageCode)
        {
            SDKPluginController?.SetLanguage(languageCode);
        }

        /// <inheritdoc />
        public void SetMediaSourceInfo(TyradsMediaSourceInfo info)
        {
            SDKPluginController?.SetMediaSourceInfo(info);
        }

        internal void NotifyOfferwallOpened()
        {
            OfferwallOpened.TryToCall();
        }

        internal void NotifyOfferwallClosed()
        {
            OfferwallClosed.TryToCall();
        }

        internal void NotifyOfferwallShowFailed(OfferwallFailReason reason)
        {
            OfferwallShowFailed.TryToCall(reason);
        }

        private void SetupUI()
        {
            IInitializationWizardFactory wizardFactory =
                ServicesLocator.Container.Single<IInitializationWizardFactory>();

            wizardFactory?.SetRoot(uiManager.OverlayLayer);

            // IPopupFactory popupFactory  = ServicesLocator.Container.Single<IPopupFactory>();
            // popupFactory?.SetRoot(uiManager.PopupLayer);
        }

        private void SubscribeToOfferwallEvents()
        {
            ITyrSDKPluginController controller = SDKPluginController;

            if (controller == null)
            {
                return;
            }

            controller.OfferwallShowFailed += NotifyOfferwallShowFailed;
        }

        private void UnsubscribeFromOfferwallEvents()
        {
            ITyrSDKPluginController controller = SDKPluginController;

            if (controller == null)
            {
                return;
            }

            controller.OfferwallShowFailed -= NotifyOfferwallShowFailed;
        }
    }
}
