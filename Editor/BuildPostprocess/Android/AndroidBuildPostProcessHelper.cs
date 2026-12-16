using System.IO;
using System.Text;

namespace TyrAds.Editor.BuildPostprocess.Android
{
    public static class AndroidBuildPostProcessHelper
    {
        private const string SrcName = "src";
        private const string MainName = "main";
        private const string ManifestName = "AndroidManifest.xml";
        private const string GradleFileName = "build.gradle";

        public static string GetManifestPath(string basePath)
        {
            StringBuilder pathBuilder = new(basePath);
            pathBuilder.Append(Path.DirectorySeparatorChar).Append(SrcName);
            pathBuilder.Append(Path.DirectorySeparatorChar).Append(MainName);
            pathBuilder.Append(Path.DirectorySeparatorChar).Append(ManifestName);

            return pathBuilder.ToString();
        }

        public static string GetGradlePath(string basePath)
        {
            StringBuilder pathBuilder = new(basePath);
            pathBuilder.Append(Path.DirectorySeparatorChar);
            pathBuilder.Append(GradleFileName);

            return pathBuilder.ToString();
        }
    }
}
