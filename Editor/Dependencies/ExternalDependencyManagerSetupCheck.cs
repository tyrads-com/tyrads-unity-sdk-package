using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace TyrAds.Editor.Dependencies
{
    /// <summary>
    /// Warns when EDM4U would copy Android libraries that the SDK already adds through Gradle: on every Android
    /// build, and once per Editor session when the active build target is Android. It never fails the build.
    /// </summary>
    internal class ExternalDependencyManagerSetupCheck : IPreprocessBuildWithReport
    {
        private const string WarningShownSessionKey = "TyrAds_ExternalDependencyManagerSetupWarningShown";

        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.Android)
            {
                return;
            }

            if (ExternalDependencyManagerSetupValidator.HasCopyModeConflict(out string warning))
            {
                Debug.LogWarning(warning);
            }
        }

        [InitializeOnLoadMethod]
        private static void ScheduleEditorWarning()
        {
            if (SessionState.GetBool(WarningShownSessionKey, false))
            {
                return;
            }

            EditorApplication.delayCall += WarnIfSetupConflicts;
        }

        private static void WarnIfSetupConflicts()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
            {
                return;
            }

            if (!ExternalDependencyManagerSetupValidator.HasCopyModeConflict(out string warning))
            {
                return;
            }

            SessionState.SetBool(WarningShownSessionKey, true);
            Debug.LogWarning(warning);
        }
    }
}
