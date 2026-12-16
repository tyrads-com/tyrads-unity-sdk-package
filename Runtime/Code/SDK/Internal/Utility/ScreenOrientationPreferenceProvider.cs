using TyrAds.Data;

// ReSharper disable UnusedType.Global
namespace TyrAds.Internal.Utility
{
    /// <summary>
    /// Converts <see cref="ScreenOrientationPreference" /> enum values to native plugin string format.
    /// Used by both Android and iOS native plugins.
    /// </summary>
    internal static class ScreenOrientationPreferenceProvider
    {
        /// <summary>
        /// Converts a nullable <see cref="ScreenOrientationPreference" /> to the native plugin string format.
        /// Returns "auto" if the value is null or None (to follow Unity player settings).
        /// </summary>
        /// <param name="orientation">The orientation preference to convert.</param>
        /// <returns>
        /// The string representation for native plugins: "auto", "portrait", "landscape", "landscape_left", or
        /// "landscape_right".
        /// </returns>
        public static string ToNativeString(ScreenOrientationPreference? orientation)
        {
            if (orientation is null or ScreenOrientationPreference.None)
            {
                return "auto"; // Use Unity player settings
            }

            return orientation.Value switch
            {
                ScreenOrientationPreference.AutoRotation => "auto",
                ScreenOrientationPreference.Portrait => "portrait",
                ScreenOrientationPreference.Landscape => "landscape",
                ScreenOrientationPreference.LandscapeLeft => "landscape_left",
                ScreenOrientationPreference.LandscapeRight => "landscape_right",
                _ => "auto",
            };
        }
    }
}
