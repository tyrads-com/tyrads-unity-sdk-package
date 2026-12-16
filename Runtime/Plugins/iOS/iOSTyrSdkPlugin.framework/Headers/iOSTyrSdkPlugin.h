//
//  iOSTyrSdkPlugin.h
//  iOSTyrSdkPlugin
//
#pragma once
#import <Foundation/Foundation.h>

//! Project version number for iOSTyrSdkPlugin.
FOUNDATION_EXPORT double iOSTyrSdkPluginVersionNumber;

//! Project version string for iOSTyrSdkPlugin.
FOUNDATION_EXPORT const unsigned char iOSTyrSdkPluginVersionString[];

// MARK: - Unity Native Interface Declarations

#ifdef __cplusplus
extern "C" {
#endif

// MARK: - Initialization
/// Initialize the iOS TyrSDK plugin
/// @return true if initialization was successful, false otherwise
bool tyrads_initialize(void);

// MARK: - Advertising ID Management
/// Start the asynchronous advertising ID fetch process
void tyrads_fetchAdvertisingIdAsync(void);

/// Check if the advertising ID fetch has completed
/// @return true if fetch is complete, false otherwise
bool tyrads_getAdvertisingIdFetchCompleted(void);

/// Get the advertising ID string (call only after fetch is complete)
/// @return Pointer to the advertising ID string, or NULL if not available
const char* tyrads_getAdvertisingId(void);

// MARK: - Device Data
/// Get device data as JSON string
/// @return Pointer to the device data JSON string
const char* tyrads_getDeviceData(void);

// MARK: - Web View Management
/// Preload a native web view with the specified URL
/// @param url The URL to load in the web view
/// @param orientationPreference The screen orientation preference: "portrait", "landscape", or "auto" (follows Unity player settings)
void tyrads_preloadNativeWebView(const char* url);
/// Open a native web view with the specified URL
/// @param url The URL to load in the web view
/// @param orientationPreference The screen orientation preference: "portrait", "landscape", or "auto" (follows Unity player settings)
void tyrads_openNativeWebView(const char* url, const char* orientationPreference);

// MARK: - Language Change Callback
/// Register language change callback function pointer
/// @param callback Function pointer to the callback function
void tyrads_registerLanguageChangeCallback(void (*callback)(const char*));

/// Notify Unity about language change
/// @param languageCode The language code to send to Unity
void tyrads_notifyLanguageChange(const char* languageCode);

// MARK: - Native Log Forwarding
/// Register the callback that receives native log lines. Called on the main thread.
/// @param callback Receives one line as UTF-8 JSON: {"level","tag","message","timestampUtc"}
void tyrads_registerNativeLogCallback(void (*callback)(const char*));

/// Set which levels are forwarded to the log callback. Nothing is forwarded until this is called.
/// @param levels TyrLogLevels flags from the Unity package (1 verbose, 2 debug, 4 info, 8 warning, 16 error); 0 forwards nothing
void tyrads_setNativeLogLevels(int levels);

// MARK: - App Tracking Transparency
/// Check if app tracking permission is granted
/// @return true if permission is granted, false otherwise
bool tyrads_hasAppTrackingPermission(void);

/// Request App Tracking Transparency permission during login.
/// The prompt is shown only while the status is notDetermined and the app is active.
/// @param callback Called once on the main thread with the resulting status:
///                 "authorized", "denied", "restricted", "notDetermined" or "unknown"
void tyrads_requestTrackingAuthorization(void (*callback)(const char*));

#ifdef __cplusplus
}
#endif
