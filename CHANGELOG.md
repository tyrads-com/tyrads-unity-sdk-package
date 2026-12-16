# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

---

## [4.0.6] - 2026-12-15

### Added

- MMP attribution support for AppsFlyer and Adjust, so installs can be attributed to their media source.
- Apple privacy manifest (`PrivacyInfo.xcprivacy`) in the iOS framework. It declares the data the SDK collects and that
  the IDFA is used for tracking. The SDK uses no required reason APIs.
- `TyrSDKLogs.LogReceived` event that delivers SDK log entries (`TyrLogEntry`) from both C# and the native plugins,
  so host apps can forward them to crash reporters, files or support tools. Handlers run on the main thread and are
  isolated from each other.
- `TyrSDKLogs.LogLevel` to change the SDK log level at runtime.
- **Write Logs To Console** toggle in the TyrSDK Settings window and `TyrSDKLogs.IsConsoleOutputEnabled` to stop SDK
  logs from being written to the Unity console, while `TyrSDKLogs.LogReceived` still receives them.
- Separate Android and iOS credentials in the TyrSDK Settings window. The existing credentials become the default,
  and each platform can optionally override them. Existing settings keep working unchanged.
- `TyrAdsSDK.androidlib` Gradle subproject that adds the SDK's Android libraries and permissions to the build, so
  Android builds work without External Dependency Manager for Unity (EDM4U)
  and without editing `AndroidManifest.xml`.
- Unity Console warning when EDM4U is set to copy `.aar` files into `Assets/Plugins/Android` instead of using the Custom
  Main Gradle Template,
  which would duplicate the SDK's Android libraries.

### Changed

- Blocked users can now open the offerwall to see the blocked page, and login reports the blocked status.
- iOS App Tracking Transparency prompt is now requested during `LoginUserAsync` instead of at SDK startup.
- The Android and iOS native plugins only forward log levels that are enabled in Unity, and follow log level changes at
  runtime.
- EDM4U is no longer required or installed by the SDK, so the OpenUPM scoped registry is no longer needed and the SDK no
  longer adds a second copy of EDM4U
  next to one in `Assets/ExternalDependencyManager`. Projects that use EDM4U must enable the Custom Main Gradle Template
  (see the README).

### Removed

- The reference manifest `Runtime/AndroidManifestReference/AndroidManifest.xml`. The SDK now adds its permissions
  automatically.
  If you copied it as `Assets/Plugins/Android/AndroidManifest.xml`, it keeps working: Android merges its permissions
  with the SDK's.

## [4.0.5] - 2026-10-03

### Changed

- Corrected iOS device data to report physical memory, the preferred language, and the detected installer source.

### Fixed

- On iPad, the offerwall requests mobile page layouts and opens external links, including App Store links, through the
  system.
- Device data now reports the OS language with its region (e.g. `en-US`) on Android and in the iOS and Editor fallbacks,
  instead of a bare language code or language name.

## [4.0.4] - 2026-08-20

### Added

- Added granular `LoginErrorCode` values (`NetworkError`, `Timeout`, `AccessDenied`, `ResponseParsingError`,
  `ServerError`)
  returned by `LoginUserAsync` on initialization failure, instead of a single generic `RequestFailed` for every
  non-success case.
- `LoginUserAsync` now automatically retries the initialization request once after a short delay on transient failures
  (network errors, timeouts, response parsing errors, server errors) before giving up.
  Credential/attestation rejections are never retried.
- `OfferwallOpened`, `OfferwallClosed`, and `OfferwallShowFailed` events to `TyrSDKPlugin` for tracking the offerwall's
  lifecycle.

### Changed

- Reworked SDK logging with configurable `LogLevel` flags, structured log tags, and caller context metadata.
- Replaced the old debug-mode toggle in `TyrSDKSettings` with persisted logger level configuration.

### Fixed

- Fixed `LoginUserAsync` on Android timeout to complete when Google Advertising ID is unavailable.
- Fixed `LoginUserAsync` on Android hanging indefinitely when the Google Play Integrity API is unresponsive.
- Fixed cancelled async calls leaving in-flight HTTP requests open until the network timeout.
- Fixed `TyrSDKPlugin` failing to persist across scene loads when its prefab instance was nested under a parent
  GameObject; it is now detached to the scene root before `DontDestroyOnLoad` is called.

## [4.0.3] - 2026-07-01

### Fixed

- Resolved a culture-sensitive string conversion issue that could produce invalid identifier type values on devices
  using certain locales (e.g. tr-TR).
- Added error handling for session data persistence to prevent SDK failures when reading corrupted session files or when
  saving session data fails.

## [4.0.2] - 2026-06-16

### Added

- Extended `LoginResult` with `ErrorCode` and `ErrorMessage` to simplify diagnosing login and initialization failures.

### Fixed

- Initialization of the SDK when tracking is limited on Android.

### Changed

- Updated the demo scene to display login errors returned by the SDK.

## [4.0.1] - 2026-05-01

### Changed

- Disable background preloading of the WebView

## [4.0.0] - 2026-03-13

### Added

- Support for sending age and gender in the initialization request via the `UserAge` and `UserGender` fields in
  `TyradsUserInfo.cs`.
- Background preloading and caching of the WebView’s last visited page after SDK initialization.
- Option to hide the Privacy Policy page in the initialization wizard.
- Option to hide the Usage Stats permission page in the initialization wizard.
- Option to set iframe orientation.

### Changed

- Android Dependency Management: Migrated from manual Gradle dependency injection to automatic dependency resolution
  using EDM4U.
- Support `placementId` in the ShowOffer API for redirecting between different offer walls.
- "Age & Gender" page moved to the webView presentation.
- `LoginUser` method migrated to async/await instead of a coroutine.
- `LoginUser` method accepts a single `LoginData` object instead of multiple individual parameters.
- `LoginUser` method returns `LoginResult` object instead of `bool`.

### Fixed

- Fixed incorrect store redirection behavior on iOS.
- Syncronized WebView orientation with app orientation on iOS.
- Added robust error handling for JSON parsing of backend responses.
- Fixed stencil-related rendering conflicts of UI masks.
- Fixed WebView rendering area.
- Fixed iframe overlap with camera punch holes and notches in landscape mode.
- Fixed unintended cleanup during scene reloads, object destruction, or multiple plugin instantiation scenarios.

### Removed

- Removed the requirement to declare the QUERY_ALL_PACKAGES permission in AndroidManifest.xml, improving compliance with
  Google Play policies.
- Removed the Premium Widget.

## [4.0.0-pre.5] - 2026-02-26

### Changed

- Android Dependency Management: Migrated from manual Gradle dependency injection to automatic dependency resolution
  using EDM4U.

## [4.0.0-pre.4] - 2026-01-29

### Added

- Background preloading and caching of the WebView’s last visited page after SDK initialization.

### Fixed

- Fixed incorrect store redirection behavior on iOS.

### Changed

- Reverted to a single session (ads unit instance).
- Replaced the local sessionId (string) with backend provided placementId (uint) for redirecting between different offer
  walls.
- Added extra device data collection on iOS for machine learning analysis:
  - `hardware`: Device hardware identifier (e.g., iPhone15,3)
  - `virtual`: Indicates if running on a virtual device (simulator/emulator)
  - `totalMemory`: Total device storage in GB
  - `connectionType`: Network connection type (WiFi/Cellular/Ethernet/None)

### Removed

- Removed the requirement to declare the QUERY_ALL_PACKAGES permission in AndroidManifest.xml, improving compliance with
  Google Play policies.
- Temporarily removed the Premium Widget.

## [4.0.0-pre.3] - 2025-12-29

### Fixed

- Fixed the compatibility with WebGL and UWP builds.

## [4.0.0-pre.2] - 2025-12-04

### Changed

- Removed service disposal from OnDestroy() in runtime plugin to prevent unintended cleanup during scene reloads, object
  destruction, or multiple plugin instantiation scenarios.
- Removed "Age & Gender" page from the initialization wizard.
- Make a WebView background black.

### Fixed

- Syncronized WebView orientation with app orientation on iOS.
- Added robust error handling for JSON parsing of backend responses.
- Fixed the session credential override validation logic.
- Fixed stencil-related rendering conflicts of UI masks.
- Fixed WebView rendering area.

## [4.0.0-pre.1] - 2025-11-17

### Added

- Support for multiple sessions (multi-instance configuration).
- Option to hide the Privacy Policy page in the initialization wizard.
- Option to hide the Usage Stats permission page in the initialization wizard.
- Option to set iframe orientation.

### Changed

- `LoginUser` method migrated to async/await instead of a coroutine.
- `LoginUser` method accepts a single `LoginData` object instead of multiple individual parameters.
- `LoginUser` method returns `LoginResult` object instead of `bool`.

### Fixed

- Fixed iframe overlap with camera punch holes and notches in landscape mode.

## [3.1.1] - 2025-10-31

### Added

- Support for sending `engagementId` via `TyradsEngagementInfo` in `LoginUser` method.

### Fixed

- Fixed iOS compatibility with iOS 12.0.
- Fixed iOS advertising ID not persisting correctly after app restart.
- Fixed nullable fields not appearing in JSON serialization when they have values.
- Fixed `gender` field being sent with value `0` causing API validation errors.

### Changed

- Made `mediaSourceName` attribute mandatory in the `TyradsMediaSourceInfo.cs`.

## [3.1.0] - 2025-10-27

### Added

- Initial release.
- Introducing unity version of TyrAds SDK based on webView solution.
- Sliding-cards visual style for Premium widget.
- Support of deeplinking routes in `TyrSDKPlugin.ShowOffers`.
- Possibility to send `UserInfo` and `MediaSourceData` in the `TyrSDKPlugin.LoginUser`.

[4.0.6]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.5...v4.0.6
[4.0.5]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.4...v4.0.5
[4.0.4]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.3...v4.0.4
[4.0.3]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.2...v4.0.3
[4.0.2]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.1...v4.0.2
[4.0.1]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.0...v4.0.1
[4.0.0]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v3.1.1...v4.0.0
[4.0.0-pre.5]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.0-pre.4...v4.0.0-pre.5
[4.0.0-pre.4]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.0-pre.3...v4.0.0-pre.4
[4.0.0-pre.3]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.0-pre.2...v4.0.0-pre.3
[4.0.0-pre.2]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v4.0.0-pre.1...v4.0.0-pre.2
[4.0.0-pre.1]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v3.1.1...v4.0.0-pre.1
[3.1.1]: https://github.com/tyrads-com/tyrads-unity-sdk-package/compare/v3.1.0...v3.1.1
[3.1.0]: https://github.com/tyrads-com/tyrads-unity-sdk-package/releases/tag/v3.1.0
