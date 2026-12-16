using System;
using System.Threading;
using System.Threading.Tasks;
using TyrAds.Data;

namespace TyrAds
{
    /// <summary>
    /// Public API of the TyrAds SDK. Get it from <see cref="TyrSDKPlugin.Instance" /> once the TyrSDKPlugin prefab is in
    /// the scene, in <c>Start</c> or later.
    /// </summary>
    public interface ITyrSDKPlugin
    {
        /// <summary>Raised when the offerwall has opened on screen.</summary>
        event Action OfferwallOpened;

        /// <summary>Raised when the user closes the offerwall.</summary>
        event Action OfferwallClosed;

        /// <summary>
        /// Raised when the offerwall can't be shown after <see cref="ShowOffers" />, with the reason: for example
        /// <see cref="OfferwallFailReason.NotReady" /> when the user has not completed the initialization wizard, or
        /// <see cref="OfferwallFailReason.LoadError" /> when the page fails to load.
        /// </summary>
        event Action<OfferwallFailReason> OfferwallShowFailed;

        /// <summary>
        /// True once <see cref="LoginUserAsync" /> has succeeded since the app started, until
        /// <see cref="ClearUserData" /> is called.
        /// </summary>
        bool IsInitialized { get; }

        /// <summary>
        /// Registers the SDK credentials and the iframe screen orientation from code. Call it before
        /// <see cref="LoginUserAsync" />. It overrides the credentials from the TyrSDK Settings window; if
        /// <see cref="InitConfig.ScreenOrientationPreference" /> is not set, the orientation follows the app instead of
        /// the Settings window value. Invalid credentials are ignored and a warning is logged.
        /// </summary>
        /// <param name="initConfig">Credentials and optional screen orientation preference.</param>
        void Init(InitConfig initConfig);

        /// <summary>
        /// Logs the user in and initializes the SDK session. Transient failures (network errors, timeouts, server
        /// errors) are retried once before the result is returned. On iOS, the App Tracking Transparency prompt is
        /// shown during this call when needed.
        /// </summary>
        /// <param name="loginData">The user to log in and optional user and media source details.</param>
        /// <param name="cancellationToken">
        /// Cancels the login; the returned task then throws <see cref="OperationCanceledException" />.
        /// </param>
        /// <returns>
        /// The login result. Check <see cref="LoginResult.IsSuccessful" />, and <see cref="LoginResult.ErrorCode" /> and
        /// <see cref="LoginResult.ErrorMessage" /> on failure. <see cref="LoginErrorCode.AlreadyInitialized" /> means the
        /// user is already logged in; <see cref="LoginErrorCode.SdkNotInitialized" /> means the SDK services failed to
        /// start.
        /// </returns>
        Task<LoginResult> LoginUserAsync(LoginData loginData, CancellationToken cancellationToken = default);

        /// <summary>
        /// Opens the offerwall. If the user has not completed the initialization wizard (privacy policy, usage stats
        /// permission), the wizard is shown first. Listen to <see cref="OfferwallOpened" /> and
        /// <see cref="OfferwallShowFailed" /> for the outcome.
        /// </summary>
        /// <param name="offersRoutingData">
        /// Optional placement and deep link route (see <see cref="TyradsDeepRoutes" />), for example to open a specific
        /// campaign. The default opens the main offerwall page.
        /// </param>
        void ShowOffers(OffersRoutingData offersRoutingData = default);

        /// <summary>Returns the publisher user ID from the last successful login, or null before the first login.</summary>
        string GetUserId();

        /// <summary>
        /// Clears the user session and the stored user data, for example when the user logs out. The registered
        /// credentials are kept, so call <see cref="LoginUserAsync" /> again before showing the offerwall.
        /// </summary>
        void ClearUserData();

        /// <summary>
        /// Changes the SDK language and saves it for later sessions. By default the SDK uses the device language. Texts
        /// without a translation for the language fall back to English.
        /// </summary>
        /// <param name="languageCode">An ISO 639-1 code such as <c>"en"</c>; see <see cref="LanguageCode" />.</param>
        void SetLanguage(string languageCode);

        /// <summary>
        /// Sets the media source used to attribute the install (e.g. mapped from an MMP via
        /// <see cref="TyrAds.Data.TyradsMMPMappers" />). Call before LoginUserAsync — the media
        /// source is sent as part of the login request, so a value set afterwards is not applied.
        /// </summary>
        void SetMediaSourceInfo(TyradsMediaSourceInfo info);
    }
}
