using TyrAds.Editor.BuildPostprocess.Android.SubProcesses;
using UnityEditor.Android;

namespace TyrAds.Editor.BuildPostprocess.Android
{
    public class TyrAdsBuildPostProcessor : IPostGenerateGradleAndroidProject
    {
        public int callbackOrder => 0;

        public void OnPostGenerateGradleAndroidProject(string path)
        {
            EnableHardwareAccelerated(path);
        }

        private void EnableHardwareAccelerated(string path)
        {
            EnableHardwareAcceleratedPostprocessBuild enableHardwareAcceleratedPostprocessBuild = new();
            enableHardwareAcceleratedPostprocessBuild.OnPostGenerateGradleAndroidProject(path);
        }
    }
}
