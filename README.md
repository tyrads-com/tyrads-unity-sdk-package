---
package-name: com.tyrads.unity-sdk
versioning: SemVer 2.0
---

# Table of Contents

- [TyrAds Unity SDK](#tyrads-unity-sdk)
    - [Benefits](#benefits)
- [Requirements](#requirements)
- [Installation](#installation)
    - [Install from a Git URL (recommended)](#install-from-a-git-url-recommended)
    - [Install from a .unitypackage](#install-from-a-unitypackage)
    - [Install from a tarball (.tgz)](#install-from-a-tarball-tgz)
    - [Demo sample](#demo-sample)
- [Getting Started](#getting-started)
    - [Scene setup](#scene-setup)
    - [Credentials setup](#credentials-setup)
    - [User Login](#user-login)
        - [Advanced Practices for personalized rewards](#advanced-practices-for-personalized-rewards)
        - [MMP Attribution (AppsFlyer & Adjust)](#mmp-attribution-appsflyer--adjust)
        - [User Age and Gender Requirement](#user-age-and-gender-requirement)
        - [Initialization and Authentication State](#initialization-and-authentication-state)
    - [Open Offerwall](#open-offerwall)
        - [Deeplinking Routes](#deeplinking-routes)
        - [Offerwall Lifecycle Events](#offerwall-lifecycle-events)
    - [Configure SDK Initialization Wizard](#configure-sdk-initialization-wizard)
    - [Receiving SDK Logs](#receiving-sdk-logs)
    - [Change Language](#change-language)
    - [Android dependencies](#android-dependencies)
    - [Android Permissions](#android-permissions)
    - [Obtaining Advertising ID's](#obtaining-advertising-ids)
    - [Privacy & Consent](#privacy--consent)
        - [What the SDK does at app start](#what-the-sdk-does-at-app-start)
        - [Waiting for user consent](#waiting-for-user-consent)
        - [Data sent at login](#data-sent-at-login)
        - [Apple Privacy Manifest](#apple-privacy-manifest)
- [Documentation](#documentation)
- [Support](#support)
- [License](#license)

# TyrAds Unity SDK

The **TyrAds Unity SDK** provides an easy way to integrate TyrAds ads and monetization features into your Unity
project.  
Supports **Android** and **iOS** platforms.

## Benefits

* The All In One Offer Wall Solution;
* Simple Integration Flow;
* WebView Rendering;
* Locale Management;
* Playtime Rewards;
* Achievements;
* Daily Rewards;

# Requirements

    •   Unity 2021.3 LTS or newer
    •   Android API Level 24+
    •   iOS 13.0+

# Installation

The **TyrAds Unity SDK** can be installed in three ways. All of them install the same package, `com.tyrads.unity-sdk`.
Use only one of them in a project; to switch, remove the SDK installed the old way first.

| Method                                                       | Best for                                                                  |
|--------------------------------------------------------------|---------------------------------------------------------------------------|
| [Git URL](#install-from-a-git-url-recommended) (recommended) | Most projects. Updates from the **_Package Manager_** window.             |
| [.unitypackage](#install-from-a-unitypackage)                | Projects that can't reach GitHub from Unity, or prefer a downloaded file. |
| [Tarball (.tgz)](#install-from-a-tarball-tgz)                | Offline or CI builds that keep a fixed SDK file in the project.           |

The `.unitypackage` and `.tgz` files are attached to every release on the
[Releases page](https://github.com/tyrads-com/tyrads-unity-sdk-package/releases/latest).

## Install from a Git URL (recommended)

1. Open the **_Package Manager_** window in Unity, if it’s not already open.
2. Open the **_Add (+)_** menu in the Package Manager’s toolbar.
3. Select **_Install package from git URL_** from the install menu.
4. Enter a Git URL in the text box:
   ```
   https://github.com/tyrads-com/tyrads-unity-sdk-package.git
   ```
5. Select `Install`.

If you want to check for updates and update **TyrAds Unity SDK** dependency to the latest version from the repository,
click **_Update_** in the **_Package Manager_** window.

If you want to install a certain version of the **TyrAds Unity SDK**, append #vX.Y.Z to pin a specific release:

```
https://github.com/tyrads-com/tyrads-unity-sdk-package.git#v4.0.6
```

## Install from a .unitypackage

1. Download `TyrAdsSDK-vX.Y.Z.unitypackage` from
   the [Releases page](https://github.com/tyrads-com/tyrads-unity-sdk-package/releases/latest).
2. In Unity, select **_Assets > Import Package > Custom Package..._** and choose the downloaded file.
3. Keep all files selected and click **_Import_**.

The SDK is imported into `Packages/com.tyrads.unity-sdk`, not into `Assets`, and shows up in the **_Package Manager_**
window
like any other package. Commit the `Packages/com.tyrads.unity-sdk` folder to version control.

To update, delete the `Packages/com.tyrads.unity-sdk` folder, then import the new `.unitypackage`.
Importing over the old version keeps files that were removed from the SDK.
Your SDK settings are stored in `Assets/Generated` and are kept.

## Install from a tarball (.tgz)

1. Download `com.tyrads.unity-sdk-X.Y.Z.tgz` from
   the [Releases page](https://github.com/tyrads-com/tyrads-unity-sdk-package/releases/latest).
2. Copy the file into your project's `Packages` folder.
3. Open the **_Package Manager_** window, open the **_Add (+)_** menu and select **_Install package from tarball..._**,
   then choose the copied file.

Unity may save an absolute path to the file in `Packages/manifest.json`. So the project also works on other machines,
make the path relative to the `Packages` folder and commit both the `.tgz` file and `manifest.json`:

```json
"com.tyrads.unity-sdk": "file:com.tyrads.unity-sdk-4.0.6.tgz"
```

To update, replace the file and the version in `manifest.json`.

Each release also has a `SHA256SUMS` file. To check a download, compare its checksum with the line for that file:

```
shasum -a 256 com.tyrads.unity-sdk-4.0.6.tgz
```

## Demo sample

To explore how to use the TyrAds Unity SDK, import the Demo example from the package’s Samples section in the Unity
Package Manager.
To run a Demo scene, please add a valid credentials from our CRM.

# Getting Started

## Scene setup

Add the `TyrSDKPlugin` prefab to your initial scene:

```
Packages/com.tyrads.unity-sdk/Runtime/Resources/TyrAds/Prefabs/TyrSDKPlugin.prefab
```

This enables API access via `SDKPlugin.Instance` in code.

### Event System Requirement

The SDK UI is built using Unity’s standard Event System (UGUI).
All interactive elements (buttons, toggles, input fields, etc.) rely on an active EventSystem in the scene to function
correctly.

Unity UI input is processed through the EventSystem and an associated input module (e.g. StandaloneInputModule or
InputSystemUIInputModule).
If no EventSystem is present, UI elements will not receive input events, which may appear as if the UI is frozen or
unresponsive.

#### When you need to take action

If your project:

* Uses a custom input system, or
* Does not include a default EventSystem in the scene,

you must ensure that an EventSystem is available when the SDK UI is active.

#### How to fix

Add an EventSystem GameObject to the scene where the SDK prefab is used.

Steps:

1. Create a new GameObject
2. Add component: EventSystem
3. Add one of the input modules:
    * StandaloneInputModule (old input system)
    * InputSystemUIInputModule (new input system)

#### Important Notes

* Unity supports only one active EventSystem per scene
* Multiple EventSystem instances may cause undefined behavior or input issues
* The SDK does not automatically include an EventSystem to avoid conflicts with existing project setups

## Credentials setup

To initialize the **TyrAds Unity SDK** you must provide the necessary credentials obtained from the TyrAds platform.
These credentials allow your application to establish secure communication with the TyrAds' backend services.
There are two supported approaches for setting up credentials: a Unity Editor–based approach and a code-based approach.

> SDK Initialization best practices:
> * **Initiate early**: It's advisable to initialize the SDK promptly after your app launches to ensure that all Tyr SDK
>   functionalities are accessible when needed.
> * **Initiate authentication**: Login to the SDK with current user details immediately after your user signs up or
>   signs in to the app to set the `userId`.

1. **Unity Editor–based approach**

   Once TyrSDK is imported, follow these steps to configure it in your project:
    * **Open the Configuration Window**

      Navigate to _**TyrSDK > TyrSDK Settings**_ to access the _**TyrSDK Settings**_ panel.
    * **Manage Credentials**

        * API Key: A 32-character hexadecimal string (Mandatory. Grabbed from TyrAds Dashboard).
        * API Secret Key: A 92-character hexadecimal string (Mandatory. Grabbed from TyrAds Dashboard).
        * Encryption Key: A 32-character hexadecimal string (Optional. Grabbed from TyrAds Dashboard).

![Screenshot of the Configuration window](https://techdoc.tyrads.com/api/assets/01a25b12-1c1e-70d3-9f42-8bff00128408)

2. **Code-based approach**

   You can also initialize credentials programmatically. Credentials could be initialized by a call:
   ```
   SessionConfig sessionConfig = new(
                    apiKey: "TestApiKey",
                    apiSecret: "TestApiSecret",
                    encryptionKey: "testEncryptionKey");
   InitConfig initConfig = new (sessionConfig);
   TyrSDKPlugin.Instance.Init(initConfig);
   ```

   `Init` must be called before `LoginUserAsync` to ensure that your credentials are properly set before the login
   process begins.

   `InitConfig` also accepts an optional `ScreenOrientationPreference` to lock the offerwall's screen orientation
   independently of your app's own orientation settings:
   ```
   InitConfig initConfig = new (sessionConfig, ScreenOrientationPreference.Portrait);
   TyrSDKPlugin.Instance.Init(initConfig);
   ```
   Available values: `None` (default, follows Unity Player Settings), `AutoRotation`, `Portrait`, `Landscape`,
   `LandscapeLeft`, `LandscapeRight`.

   **Notes**

   If credentials are configured both in the Editor and via code, the programmatic initialization will override the
   Editor settings at runtime.

   **Using Different Credentials for Android and iOS**

   In some projects, you may need different credentials per platform (e.g., separate API keys for iOS and Android). Both
   approaches support this.

    * **Editor:** in the **_TyrSDK Settings_** window, enable the **Android Override** and/or **iOS Override** toggle
      and enter that platform's credentials.
      The credentials above act as the default and are used for any platform that has no override enabled.
    * **Code:** detect the active platform at runtime and provide the matching credentials:
      ```
      string apiKey = "DEFAULT_API_KEY";
      string apiSecret = "DEFAULT_API_SECRET";
      string encryptionKey = "DEFAULT_ENCRYPTION_KEY";
 
      #if UNITY_ANDROID
        apiKey = "ANDROID_API_KEY";
        apiSecret = "ANDROID_API_SECRET";
        encryptionKey = "ANDROID_ENCRYPTION_KEY";
      #elif UNITY_IOS
        apiKey = "IOS_API_KEY";
        apiSecret = "IOS_API_SECRET";
        encryptionKey = "IOS_ENCRYPTION_KEY";
      #endif
 
      SessionConfig sessionConfig = new(
                          apiKey: apiKey,
                          apiSecret: apiSecret,
                          encryptionKey: encryptionKey);
      InitConfig initConfig = new (sessionConfig);
      TyrSDKPlugin.Instance.Init(initConfig);
      ```

## User Login

Upon initializing the SDK, the mandatory step is to log in the user.
However, passing a user ID is optional and is only necessary when the publisher operates its own user system.
This login process ensures that user interactions with the offerwall are accurately tracked and attributed within the
application.

```
LoginData loginData = new LoginData(userId: "userId"); //userID is optional
_ = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);
```

> * If you do not provide a user ID, it will be generated automatically and stored in app storage. In that case,
>   uninstalling the app will erase the ID and the user’s progress.
> * **Preferred: supply a backend-controlled, stable user ID (or equivalent) so progress persists across reinstalls and
>   device changes.**

To determine when initialization has completed, you can await the login operation and read the relevant data from the
returned `LoginResult`:

```
LoginData loginData = new LoginData(userId: "userId");
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);

if (result.IsSuccessful)
{
   //do anything what you want after successful init...
}
```

If you don’t set a user ID in LoginUser, you can retrieve the generated user ID after successful initialization by
calling the following method:

```
var userId = TyrSDKPlugin.Instance.GetUserId();
```

### Advanced Practices for personalized rewards

> To maximize the value to the user sending us more data about the user and where they came from allow us to customize
> the reward experience.
> This can be used to provide feedback of quality of users as well as customize the earnings journey of different
> segments of users.

To maximize the value of our Tyr SDK please follow the advanced options for user login.
This will allow us to personalize the rewards for the user event further and maximize the earnings for you as publisher.

```
var userInfo = new TyradsUserInfo(
    userPhoneNumber: "+1234567890",
    userEmail: "demo@example.com",
    userGroup: "premium_users"
);

var mediaSourceInfo = new TyradsMediaSourceInfo(
    mediaSourceName: "Facebook", //mandatory
    mediaCampaignName: "Summer Sale Campaign",
    mediaSourceId: "fb_123",
    mediaSubSourceId: "fb_sub_456",
    incentivized: true,
    mediaAdsetName: "Summer Sale Adset",
    mediaAdsetId: "adset_789",
    mediaCreativeName: "Summer Sale Creative",
    mediaCreativeId: "creative_101",
    sub1: "campaign_source",
    sub2: "ad_group",
    sub3: "creative_type",
    sub4: "placement",
    sub5: "custom_param"
);

var engagementInfo = new TyradsEngagementInfo(
    engagementId: 12345  // Unique identifier for tracking user engagement
);

LoginData loginData = new LoginData("userID", userInfo, mediaSourceInfo, engagementInfo);
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);
```

[Sending Media Source Data](https://sdk-doc.tyrads.com/getting-started/advanced-options/sending-media-source-data)

[Sending User Segments / User Info](https://sdk-doc.tyrads.com/getting-started/advanced-options/sending-user-segments-user-info)

### MMP Attribution (AppsFlyer & Adjust)

If you already use a Mobile Measurement Partner (MMP) such as **AppsFlyer** or **Adjust**, you can forward its
attribution data to Tyrads so installs are attributed to the media source that acquired the user. Instead of building a
`TyradsMediaSourceInfo` by hand, the SDK provides `TyradsMMPMappers` to convert the MMP payload for you, and
`TyrSDKPlugin.Instance.SetMediaSourceInfo(...)` to hand it to the SDK.

> ⚠️ **You must set the media source _before_ calling `LoginUserAsync`.**
> Attribution is sent as part of the login request, so a mapper set *after* login has no effect on that session — the
> install is recorded with no media source. Always call `SetMediaSourceInfo(...)` (as soon as the MMP delivers its
> attribution, typically inside the MMP callback) **first**, then call `LoginUserAsync`.

**AppsFlyer**

Map the conversion data delivered by AppsFlyer and set it before login:

```
// Inside your IAppsFlyerConversionData implementation
public void onConversionDataSuccess(string conversionData)
{
    TyrSDKPlugin.Instance.SetMediaSourceInfo(TyradsMMPMappers.FromAppsFlyer(conversionData));
}
```

**Adjust**

On any session after the first, Adjust already has the attribution cached and returns it **synchronously** from
`Adjust.getAttribution()`. Check that first and only fall back to the async `AttributionChanged` delegate on a genuine
first launch (where attribution isn't resolved yet). This lets returning users skip the resolve/timeout window entirely
and only pays the async path on the one session where it's actually needed:

```
private void SetInitialMediaSource()
{
    AdjustAttribution cached = Adjust.getAttribution();
    if (cached != null)
    {
        TyrSDKPlugin.Instance.SetMediaSourceInfo(TyradsMMPMappers.FromAdjust(ToDictionary(cached)));
        return;
    }

    // First launch: attribution isn't resolved yet — wait for the async callback.
    Adjust.attributionChangedDelegate = OnAttribution;
}

private static void OnAttribution(AdjustAttribution attribution)
{
    TyrSDKPlugin.Instance.SetMediaSourceInfo(TyradsMMPMappers.FromAdjust(ToDictionary(attribution)));
}

private static Dictionary<string, object> ToDictionary(AdjustAttribution attribution)
{
    return new Dictionary<string, object>
    {
        ["network"]       = attribution.Network,
        ["campaign"]      = attribution.Campaign,
        ["tracker_token"] = attribution.TrackerToken,
        ["tracker_name"]  = attribution.TrackerName,
        ["adgroup"]       = attribution.Adgroup,
        ["creative"]      = attribution.Creative,
        ["click_label"]   = attribution.ClickLabel
    };
}
```

**Then log in as usual**

Once the media source has been set, no `mediaSourceInfo` needs to be passed in `LoginData`:

```
LoginData loginData = new LoginData(userId: "userId");
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);
```

Available mappers:

- `TyradsMMPMappers.FromAppsFlyer(string conversionDataJson)` — the raw JSON string from `onConversionDataSuccess`.
- `TyradsMMPMappers.FromAppsFlyer(IDictionary<string, object> data)` — already-parsed conversion data.
- `TyradsMMPMappers.FromAdjust(IDictionary<string, object> data)` — Adjust attribution fields.

> If your MMP callback can arrive after startup, make sure your login flow waits for it (or a short timeout) so
> `SetMediaSourceInfo` runs before `LoginUserAsync`. If you already know the media source without an MMP, you can still
> build a `TyradsMediaSourceInfo` manually and pass it in `LoginData` —
> see [Advanced Practices for personalized rewards](#advanced-practices-for-personalized-rewards) above.

### User Age and Gender Requirement

Before users can participate in reward activities, the SDK requires their age and gender to comply with partner
requirements and properly configure available campaigns.
If this information has not been provided, the SDK will automatically display a User Information page when the user
opens any SDK screen that requires reward eligibility.
After the data is submitted, it is stored and the page will not appear again unless the SDK state is reset.

**Providing Age & Gender via API**

If your application already collects age and gender, you can provide this information directly to the SDK.
In this case, the User Information page will not be shown, ensuring a smoother user experience without additional
prompts.

```
var userInfo = new TyradsUserInfo(
    userAge: 20,
    userGender: UserGender.Male
);

LoginData loginData = new LoginData("userID", userInfo);
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);
```

Providing user information programmatically is recommended when the application already manages user profiles or
collects demographic data during onboarding.

### Initialization and Authentication State

After the SDK completes its startup flow, it is important to clearly understand what “initialization” means in this
context.

Although internally the SDK performs an initialization request, from a product and API perspective this step is
effectively a user authentication (login) process.
Once this flow completes successfully, the SDK is fully ready for use.
To allow developers to reliably verify this state, the SDK exposes a dedicated property that indicates whether the
initialization/authentication process has finished successfully.

```
if (TyrSDKPlugin.Instance.IsInitialized)
{
// your logic there
}
```

> The SDK exposes an `Init(...)` method, but its purpose is sometimes misunderstood and confused with `IsInitialized`.
>
> `Init(...)` method does not initialize the SDK. Instead, this method is responsible for configuring the SDK with the
> required parameters that will later be used during the authentication phase (in `LoginUserAsync(...)` method).

**Key Notes**

* `IsInitialized` reflects both:
    * Successful SDK setup
    * Successful user authentication
* A `true` value guarantees that:
    * All required backend requests are completed
    * The SDK is in a valid, ready-to-use state
* A `false` value means:
    * Initialization/authentication is still in progress, or
    * The process has failed

**Handling Login Errors**

When `LoginUserAsync` fails, the returned `LoginResult.ErrorCode` (`LoginErrorCode`) tells you why:

```
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);

if (!result.IsSuccessful)
{
    Debug.LogWarning($"{result.ErrorCode}: {result.ErrorMessage}");
}
```

`LoginErrorCode` values: `None`, `SdkNotInitialized`, `MissingLoginData`, `MissingCredentials`, `AlreadyInitialized`,
`RequestFailed`, `SessionRegistrationFailed`, `NativePluginNotInitialized`, `NetworkError`, `Timeout`, `AccessDenied`,
`ResponseParsingError`, `ServerError`.

On transient failures (`NetworkError`, `Timeout`, `ResponseParsingError`, `ServerError`) the SDK automatically retries
the initialization request once after a short delay before returning a failed `LoginResult`. Credential/attestation
rejections and blocked users (both reported as `AccessDenied`) are never retried.

**Blocked users**

If the backend reports the user as blocked, `LoginUserAsync` returns `IsSuccessful == false` with
`ErrorCode == LoginErrorCode.AccessDenied`,
and `LoginResult.BlockedData` is set (`AccessStatus` and `MessageKey`). Check `BlockedData` to tell a blocked user apart
from a rejected credential or attestation.
A blocked user can still open the offerwall, which shows the blocked page.

```
LoginResult result = await TyrSDKPlugin.Instance.LoginUserAsync(loginData);

if (!result.IsSuccessful && result.BlockedData != null)
{
    Debug.LogWarning($"User is blocked: {result.BlockedData.AccessStatus} ({result.BlockedData.MessageKey})");
    // e.g. offer a button that calls ShowOffers(...) to show the blocked page
}
```

## Open Offerwall

Once the SDK is initialized, you can present the offerwall to the user by calling the appropriate method from the TyrAds
SDK.
This is done by creating an OffersRoutingData instance with a specific placementId and passing it to the ShowOffers
method.

The placementId (for example, 123) defines the placement configured on the backend and determines which offerwall
content will be shown.

```
OffersRoutingData offersRoutingData = new OffersRoutingData(placementId: 123); 
TyrSDKPlugin.Instance.ShowOffers(offersRoutingData);
```

This call opens the offerwall, where users can interact with available offers, advertisements, or promotions and earn
rewards or incentives based on their engagement.

### Deeplinking Routes

The Tyrads SDK supports deeplinking to specific sections of the offerwall.
When initializing or interacting with the SDK, you can specify a route to open a particular page.
For campaign-specific routes, you'll need to provide the campaignID as well.
Available routes and their usage:

* `TyradsDeepRoutes.Offers` - opens the Campaigns Page
* `TyradsDeepRoutes.ActiveOffers` - opens the Activated Campaigns Page
* `TyradsDeepRoutes.Offer` - opens the Campaign Details Page (requires campaignID)
* `TyradsDeepRoutes.Support` - opens the Campaign Tickets Page (requires campaignID)

```
//Use TyradsDeepRoutes class to avoid typos
OffersRoutingData offersRoutingData = new OffersRoutingData(placementId: 345, TyradsDeepRoutes.Offers); 
TyrSDKPlugin.Instance.ShowOffers(offersRoutingData);

//Specify a route and campaignID
OffersRoutingData offersRoutingData = new OffersRoutingData(placementId: 231, TyradsDeepRoutes.Offer, campaignId: "111"); 
TyrSDKPlugin.Instance.ShowOffers(offersRoutingData);
```

### Offerwall Lifecycle Events

`TyrSDKPlugin` exposes events so you can react to the offerwall's open/close lifecycle, for example to pause gameplay
while it's shown or to resume it once the user is done.

```
TyrSDKPlugin.Instance.OfferwallOpened += OnOfferwallOpened;
TyrSDKPlugin.Instance.OfferwallClosed += OnOfferwallClosed;
TyrSDKPlugin.Instance.OfferwallShowFailed += OnOfferwallShowFailed;

private void OnOfferwallOpened()
{
    // e.g. pause gameplay
}

private void OnOfferwallClosed()
{
    // e.g. resume gameplay
}

private void OnOfferwallShowFailed(OfferwallFailReason reason)
{
    // e.g. show a fallback UI; reason indicates why the offerwall could not be shown
}
```

`OfferwallFailReason` values: `Unknown`, `NotReady`, `InvalidConfiguration`, `NativePluginUnavailable`, `LoadError`.

## Configure SDK Initialization Wizard

By default, before opening any offers page, the TyrAds SDK shows an initialization wizard, where the user can read and
accept the TyrAds Privacy Policy,
give access to the usage stats permit (only on Android) and provide information about age and gender.
You are able to disable presentation of the privacy policy and usage stats permit pages.

To do that follow next steps:

1. Navigate to _**TyrSDK > TyrSDK Settings**_ to open the _**TyrSDK Settings**_ panel.
2. Select the **Settings** tab.
3. Switch toggles for 'Show Privacy Policy Page' and 'Show Usage Stats Permit Page'.

The same **Settings** tab also has a **Log Level** field (flags-based: `Verbose`, `Debug`, `Info`, `Warning`, `Error`)
controlling which SDK log messages are written to the console (see [Receiving SDK Logs](#receiving-sdk-logs) to change
it at runtime),
a **Write Logs To Console** toggle that stops the SDK from writing to the Unity console while `TyrSDKLogs.LogReceived`
keeps receiving entries, and an **Iframe Settings** section exposing the same `Screen Orientation Preference` described
above as an editor-configurable default.
Note that calling `Init(initConfig)` from code always supersedes this default at runtime — if you don't pass a
`ScreenOrientationPreference` to `InitConfig`,
it resets to "auto" rather than falling back to the Editor value, the same way code-based credentials override
Editor-configured ones.

![Screenshot of the Settings tab](https://techdoc.tyrads.com/api/assets/01a25b7d-f4de-7002-ac52-2a5fca709fa0)

## Receiving SDK Logs

The SDK writes its logs to the Unity console (and so to logcat on Android and the Xcode console on iOS).
To also send them somewhere else, for example a crash reporter, a log file, or your own support tools, subscribe to
`TyrSDKLogs.LogReceived`.
The event receives SDK logs from both the C# code and the native Android/iOS plugin, as `TyrLogEntry` values:

| Property           | Description                                                                                     |
|--------------------|-------------------------------------------------------------------------------------------------|
| `Level`            | `TyrLogLevels`: `Verbose`, `Debug`, `Info`, `Warning` or `Error`.                               |
| `Tag`              | Area of the SDK, for example `Network` or `Native`.                                             |
| `Message`          | Plain-text message.                                                                             |
| `TimestampUtc`     | When the entry was produced. For native entries this is the time on the native side.            |
| `Source`           | `TyrLogSource.Managed` (C#) or `TyrLogSource.Native` (Android/iOS plugin).                      |
| `ExceptionSummary` | Exception type, message and stack trace for entries logged with an exception; otherwise `null`. |

`TyrLogEntry.ToString()` formats an entry as one line, for example
`2026-11-18T10:00:00.000Z [Warning][Network] message`.

```
using TyrAds;
using TyrAds.Data;

private void Awake()
{
    TyrSDKLogs.LogReceived += HandleTyrAdsLog;
}

private void OnDestroy()
{
    TyrSDKLogs.LogReceived -= HandleTyrAdsLog;
}

private void HandleTyrAdsLog(TyrLogEntry entry)
{
    if (entry.Level == TyrLogLevels.Error)
    {
        // e.g. attach to your crash reporter as a breadcrumb or non-fatal error
        MyCrashReporter.LogNonFatal($"TyrAds: {entry}");
    }
}
```

Writing every entry to a file that your support team can ask players for:

```
private StreamWriter _tyrAdsLogFile;

private void Awake()
{
    string path = Path.Combine(Application.persistentDataPath, "tyrads-sdk.log");
    _tyrAdsLogFile = new StreamWriter(path, append: true) { AutoFlush = true };
    TyrSDKLogs.LogReceived += entry => _tyrAdsLogFile.WriteLine(entry.ToString());
}
```

What the SDK guarantees:

- **Main thread.** Handlers are always called on the Unity main thread, also for logs produced on background threads.
- **Sanitized content.** Messages are plain text with tokens and other secrets redacted, and Error entries are safe to
  forward to a crash reporter.
- **Isolation.** A handler that throws is reported to the Unity console and does not affect other handlers or the SDK.
- **No loops.** Entries the SDK logs while one of your handlers is running are written to the console but not sent to
  `LogReceived` again, so handlers may call SDK methods.
- **Lifetime.** Subscribe in `Awake` or later. Subscribers are cleared when a play session starts, also when Enter Play
  Mode Options skip the domain reload.

### Log level at runtime

Only entries whose level is enabled are written to the console and sent to `LogReceived`.
`TyrSDKLogs.LogLevel` is a flags value (`TyrLogLevels`), so every level you want must be included: enabling `Info` does
not enable `Warning` or `Error` for you.
The default is the **Log Level** field in the **TyrSDK Settings** window (`Warning` and `Error`). To change it from
code, set `TyrSDKLogs.LogLevel`
from the main thread, in `Awake` or later:

```
TyrSDKLogs.LogLevel = TyrLogLevels.Info | TyrLogLevels.Warning | TyrLogLevels.Error;   // Info, Warning and Error only
TyrSDKLogs.LogLevel = TyrLogLevels.None;   // turn SDK logging off
```

Setting it replaces the Settings window value for the current session with the given levels.

### Console output

To handle SDK logs only through `LogReceived`, for example to route them through your own logger without duplicate
console lines,
turn off **Write Logs To Console** in the **TyrSDK Settings** window, or set it from code in `Awake` or later:

```
TyrSDKLogs.IsConsoleOutputEnabled = false;
```

The log level still applies, and native logs are still forwarded to `LogReceived`.

## Change Language

Use the following to change the **TyrAds Unity SDK** language and update its internal locale settings:

```
TyrSDKPlugin.Instance.SetLanguage(LanguageCode.English);
```

**Parameters:**

* `languageCode` (string): A string representing the desired language code (e.g., "`en`" for English, "`es`" for
  Spanish).
  This should be a valid ISO 639-1 language code.

  Supported languages: English (`en`), German (`de`), Spanish (`es`), French (`fr`), Indonesian (`id`), Japanese (`ja`),
  Korean (`ko`), Chinese Simplified (`zh-Hans-CN`), Chinese Traditional (`zh-Hant-CN`, `zh-Hant-HK`, `zh-Hant-TW`).

  `LanguageCode` exposes a named constant for each of these (e.g. `LanguageCode.English`, `LanguageCode.German`), except
  the Chinese Traditional variants, which aren't exposed as constants yet and should be passed as raw strings (e.g.
  `SetLanguage("zh-Hant-TW")`).

**Notes:**

* By default, the **TyrAds Unity SDK** uses the device’s system language.
* This method saves the selected language in shared preferences so it persists across sessions.
* The SDK does not validate the language code you pass in — an unsupported code is simply stored and used as-is.
  Any individual text that has no translation for the active language falls back to **English** for that string, rather
  than the whole SDK reverting to English.

## Android dependencies

The SDK needs these Android libraries: AndroidX Core, Google Play Integrity.
It adds them to your Gradle build itself through the `TyrAdsSDK.androidlib` Gradle subproject inside the package,
so you don't need to install anything or edit Gradle files.

### Using External Dependency Manager for Unity (EDM4U)

EDM4U is optional. If your project already uses it (many ad and Firebase SDKs include it), EDM4U also picks up the SDK's
`TyrAdsDependencies.xml` and resolves the same libraries together with your other SDKs. Gradle keeps one copy of each
library.

For this to work, EDM4U must write the libraries into your Gradle template rather than copy `.aar` files into
`Assets/Plugins/Android`:

1. In **_Project Settings > Player > Android > Publishing Settings_**, enable **_Custom Main Gradle Template_** and
   **_Custom Gradle Properties Template_**.
2. In **_Assets > External Dependency Manager > Android Resolver > Settings_**, keep **_Patch mainTemplate.gradle_**
   enabled.
3. Run **_Assets > External Dependency Manager > Android Resolver > Force Resolve_**.

Copied `.aar` files of the same libraries cause "Duplicate class" errors in the Android build.
The SDK logs a warning in the Unity Console when it detects this setup.

## Android Permissions

The SDK's Android plugin declares the permissions it needs, and Android's manifest merger adds them to your app's
manifest automatically, so you don't need to edit `AndroidManifest.xml`:

| Permission                                | Used for                                                                                                |
|-------------------------------------------|---------------------------------------------------------------------------------------------------------|
| `INTERNET`, `ACCESS_NETWORK_STATE`        | Network requests                                                                                        |
| `com.google.android.gms.permission.AD_ID` | Reading the Advertising ID                                                                              |
| `PACKAGE_USAGE_STATS`                     | Playtime rewards. The user grants it on a system Settings screen opened from the SDK's Usage Stats page |

To remove a permission your app doesn't need, for example `PACKAGE_USAGE_STATS` when you hide the Usage Stats page,
add this inside the `<manifest>` tag of `Assets/Plugins/Android/AndroidManifest.xml`:

```
<uses-permission android:name="android.permission.PACKAGE_USAGE_STATS" tools:node="remove" />
```

The `<manifest>` tag must declare `xmlns:tools="http://schemas.android.com/tools"`.

### Optional: READ_PHONE_STATE

The SDK reports more detailed device data when the user has granted `READ_PHONE_STATE`. The SDK doesn't declare or
request this permission.
If your app already uses it, declare it in your manifest and request it at runtime as usual; the SDK picks it up
automatically.

## Obtaining Advertising ID's

**Android 12+**

Apps that target API level 31 (Android 12) or higher need the Google Play services `AD_ID` normal permission.
The SDK declares it for you (see [Android Permissions](#android-permissions)), so you don't need to add it to your
`AndroidManifest.xml`.
Don't remove it: the SDK uses it to read the Advertising ID.

You can read more about Google Advertising ID
changes [here](https://support.google.com/googleplay/android-developer/answer/6048248).

**iOS 14+**

`NSUserTrackingUsageDescription` should be added to `Info.plist` file like

```
<key>NSUserTrackingUsageDescription</key>
<string>Your explanation of why the app uses the advertising identifier</string>
```

The SDK includes a Unity build post-process that adds this to the build’s `Info.plist`.
If your `Info.plist` already has this key, the SDK keeps your text.

**Request IDFA Permission**

Tyrads SDK can work with or without the IDFA permission on iOS 14+.
If no permission is granted in the ATT popup, the SDK will serve non personalized offers to the user.
In that scenario the conversion is expected to be lower.
Offerwall integrations perform better compared to when no IDFA permission is given.

When and how the ATT popup is shown:

* The popup is shown during `LoginUserAsync`, never when the app starts. If you want users to see context first, show
  your own explanation screen before calling login.
* If the user has already answered ATT, the SDK uses that answer and does not ask again. You can show your own ATT popup
  before login.
* If the app is not on screen yet, the SDK waits until it is before showing the popup, so the request is not lost.
* If `NSUserTrackingUsageDescription` is missing from `Info.plist`, the SDK skips the popup and logs a warning instead
  of crashing the app.
* The SDK reads the IDFA only if the user allows tracking. Otherwise it sends a non-tracking ID.

> In SDK versions before 4.0.6, the ATT popup was shown as soon as the app started, before your own code could run.

## Privacy & Consent

### What the SDK does at app start

The SDK sets itself up automatically when the app starts, before the first scene loads. This setup only prepares the SDK
on the device:

* It sends nothing to TyrAds.
* It does not read the advertising ID and does not show the ATT popup.
* On Android, it asks Google Play for a [Play Integrity](https://developer.android.com/google/play/integrity) token,
  which helps detect fraud.
  This request goes to Google, not TyrAds, and contains no user data. The token is kept in memory and sent to TyrAds
  only at login.

### Waiting for user consent

The SDK starts talking to TyrAds only when you call `LoginUserAsync`. `Init(...)` only stores your credentials on the
device.

If your app needs user consent first (for example GDPR or your own consent screen):

1. Keep the `TyrSDKPlugin` prefab in your first scene as usual.
2. Show your consent screen.
3. After the user accepts, call `Init(...)` and `LoginUserAsync(...)`.
4. Do not call `ShowOffers()` before login.

Until login, the SDK sends no user or device data to TyrAds and shows no permission popups.

### Data sent at login

`LoginUserAsync` sends the data TyrAds needs to show and reward offers:

* User ID, or the ID the SDK generated if you did not provide one.
* The advertising ID: GAID on Android; on iOS, the IDFA only if the user allowed tracking, otherwise a non-tracking ID.
* On iOS, the IDFV (identifier for vendor).
* Device details such as model, OS version, language and network type. On Android, this also includes the Android ID and
  build details.
* On Android, the Play Integrity token.
* Data you pass yourself in `LoginData`: age, gender, email, phone, user group and media source information.

On Android, app usage statistics are sent only if the user grants Usage Access on the SDK's permission page.

The SDK talks to these domains:

| Domain           | Used for                             |
|------------------|--------------------------------------|
| `api.tyrads.com` | Login and other SDK requests         |
| `sdk.tyrads.com` | The offerwall, shown inside your app |

### Apple Privacy Manifest

The iOS framework (`iOSTyrSdkPlugin.framework`) includes a privacy manifest (`PrivacyInfo.xcprivacy`).
Xcode adds it to your app's privacy report automatically, so you don't need to copy it into your own manifest.

**Required reason APIs**

The SDK does not use any of Apple's required reason APIs.

> SDK versions before 4.0.6 use UserDefaults and ship no privacy manifest, which can cause the `ITMS-91053` warning on
> upload.
> If you can't update yet, declare `NSPrivacyAccessedAPICategoryUserDefaults` with reason `CA92.1` in your app's own
> `PrivacyInfo.xcprivacy`.

# Documentation

Full documentation is available at:
👉 https://sdk-doc.tyrads.com

# Support

If you encounter any issues or have feature requests, please contact us:
• 📧 Email: tech@tyrads.com

# License

© 2026 Tyrads PTE. LTD. All rights reserved.

