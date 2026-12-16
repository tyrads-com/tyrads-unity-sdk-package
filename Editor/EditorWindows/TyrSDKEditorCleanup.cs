#if UNITY_EDITOR
using System;
using TyrAds.Internal.Infrastructure.Initializer;
using UnityEditor;

namespace TyrAds.Editor.EditorWindows
{
    [InitializeOnLoad]
    public static class TyrSDKEditorCleanup
    {
        static TyrSDKEditorCleanup()
        {
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state == PlayModeStateChange.ExitingPlayMode)
            {
                TryDisposeServices();
            }
        }

        private static void TryDisposeServices()
        {
            try
            {
                Bootstrapper.Reset();
            }
            catch (Exception)
            {
                // ignored
            }
        }
    }
}
#endif
