#if UNITY_EDITOR
using TyrAds.Internal.Utility;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows
{
    internal static class SDKEditorTools
    {
        [MenuItem("TyrSDK/Tools/Reset User Data")]
        public static void ClearSDKData()
        {
            SessionFileUtils.DeleteSessionFiles();
            Debug.Log("[TyrSDK] Cleared relevant User Data.");
        }
    }
}
#endif
