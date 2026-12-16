using System.Xml;
using Debug = UnityEngine.Debug;

namespace TyrAds.Editor.BuildPostprocess.Android.SubProcesses
{
    public class EnableHardwareAcceleratedPostprocessBuild
    {
        public void OnPostGenerateGradleAndroidProject(string basePath)
        {
            Debug.Log("Start AndroidManifest.xml adjustment to force enable hardware acceleration...");
            AndroidManifest androidManifest = new(AndroidBuildPostProcessHelper.GetManifestPath(basePath));
            androidManifest.SetHardwareAccelerated(true);
            androidManifest.Save();
        }
    }

    internal class AndroidManifest : AndroidXmlDocument
    {
        private const string AndroidHardwareAcceleratedAttribute = "android:hardwareAccelerated";

        private const string ActivityWithLaunchIntentPath =
            "/manifest/application/activity[intent-filter/action/@android:name='android.intent.action.MAIN' and " +
            "intent-filter/category/@android:name='android.intent.category.LAUNCHER']";

        public AndroidManifest(string path) : base(path)
        {
        }

        internal void SetHardwareAccelerated(bool enabled)
        {
            if (GetActivityWithLaunchIntent() is not XmlElement activity)
            {
                Debug.LogWarning("Can't get xml element of activity to set hardware accelerated to true.");

                return;
            }

            activity.SetAttribute(AndroidHardwareAcceleratedAttribute, enabled ? true.ToString() : false.ToString());

            Debug.LogWarning(
                $"Set hardware accelerated to {activity.GetAttribute(AndroidHardwareAcceleratedAttribute)}");
        }

        private XmlNode GetActivityWithLaunchIntent()
        {
            return SelectSingleNode(ActivityWithLaunchIntentPath, NamespaceManager);
        }
    }
}
