#if UNITY_EDITOR && UNITY_IOS
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Callbacks;
using UnityEditor.iOS.Xcode;
using UnityEditor.iOS.Xcode.Extensions;
using UnityEngine;

namespace TyrAds.Editor.BuildPostprocess.iOS
{
    public static class IOSPostProcessBuild
    {
        private const string DebugTag = "[" + nameof(IOSPostProcessBuild) + "]";
        private const string TyrSdkIOSPluginFramework = "iOSTyrSdkPlugin.framework";
        private const string TyrSdkIOSPluginFrameworkPath =
            "Frameworks/com.tyrads.unity-sdk/Runtime/Plugins/iOS/" + TyrSdkIOSPluginFramework;

        [PostProcessBuild(1)]
        public static void OnPostprocessBuild(BuildTarget buildTarget, string path)
        {

            if (buildTarget != BuildTarget.iOS)
            {
                return;
            }
            Debug.Log($"{DebugTag} Processing iOS build at: {path}");

            ConfigureInfoPlist(path);
            HandleFrameworkEmbedding(path);

            Debug.Log($"{DebugTag} iOS build post-processing completed successfully");
        }


        private static void ConfigureInfoPlist(string buildPath)
        {
            try
            {
                string plistPath = Path.Combine(buildPath, "Info.plist");

                if (!File.Exists(plistPath))
                {
                    Debug.LogError($"{DebugTag} Info.plist not found at: {plistPath}");

                    return;
                }

                PlistDocument plist = new();
                plist.ReadFromString(File.ReadAllText(plistPath));

                PlistElementDict rootDict = plist.root;

                AddPrivacyUsageDescription(rootDict, "NSUserTrackingUsageDescription",
                    "This app used device identification to personalize your rewards experience, track your progress, and provide tailored offers.");

                AddPrivacyUsageDescription(rootDict, "NSCameraUsageDescription",
                    "This app needs camera access to take photos for upload.");

                AddPrivacyUsageDescription(rootDict, "NSPhotoLibraryUsageDescription",
                    "This app needs access to your photo library to upload images.");

                File.WriteAllText(plistPath, plist.WriteToString());

                Debug.Log($"{DebugTag} Successfully added privacy usage descriptions to Info.plist.");
            }
            catch (Exception ex)
            {
                Debug.LogError($"{DebugTag} Error configuring Info.plist: {ex}");
            }
        }

        private static void AddPrivacyUsageDescription(PlistElementDict rootDict, string key, string description)
        {
            if (rootDict.values.ContainsKey(key))
            {
                Debug.Log($"{DebugTag} Info.plist already contains '{key}'. No changes made.");
            }
            else
            {
                rootDict.SetString(key, description);
                Debug.Log($"{DebugTag} Successfully added '{key}' to Info.plist.");
            }
        }

        private static void HandleFrameworkEmbedding(string buildPath)
        {
            try
            {
                string projPath = PBXProject.GetPBXProjectPath(buildPath);
                PBXProject proj = new();
                proj.ReadFromFile(projPath);
                string mainTarget = proj.GetUnityMainTargetGuid();
                string unityFramework = proj.GetUnityFrameworkTargetGuid();
                
                EmbedFramework(proj, buildPath, mainTarget, unityFramework, TyrSdkIOSPluginFramework, TyrSdkIOSPluginFrameworkPath, false);
                
                File.WriteAllText(projPath, proj.WriteToString());
            }
            catch (Exception ex)
            {
                throw new BuildFailedException($"{DebugTag} Error handling framework embedding: {ex}");
            }
        }

        private static void EmbedFramework(PBXProject proj, string buildPath, string mainTarget, string unityFramework, string frameworkName, string frameworkPath, bool requiresSwiftLibraries)
        {
            string frameworkFullPath = Path.Combine(buildPath, frameworkPath);
            
            if (!Directory.Exists(frameworkFullPath))
            {
                string frameworksDirectory = Path.Combine(buildPath, "Frameworks");
                string[] matches = Directory.Exists(frameworksDirectory)
                    ? Directory.GetDirectories(frameworksDirectory, frameworkName, SearchOption.AllDirectories)
                    : Array.Empty<string>();

                if (matches.Length != 1)
                {
                    throw new BuildFailedException($"{DebugTag} Expected one exported {frameworkName}, found {matches.Length}. Check the SDK's iOS plugin import settings.");
                }

                frameworkFullPath = matches[0];
                frameworkPath = frameworkFullPath.Substring(buildPath.TrimEnd('/', '\\').Length + 1).Replace('\\', '/');
            }

            string binaryPath = Path.Combine(frameworkFullPath, Path.GetFileNameWithoutExtension(frameworkName));
            if (!File.Exists(binaryPath))
            {
                throw new BuildFailedException($"{DebugTag} Framework executable not found at: {binaryPath}");
            }

            string fileGuid = proj.FindFileGuidByProjectPath(frameworkPath);
            if (string.IsNullOrEmpty(fileGuid))
            {
                fileGuid = proj.AddFile(frameworkPath, frameworkPath, PBXSourceTree.Source);
            }

            proj.AddFileToBuild(unityFramework, fileGuid);
                proj.AddFileToEmbedFrameworks(mainTarget, fileGuid);

                if (requiresSwiftLibraries)
                {
                    proj.SetBuildProperty(mainTarget, "ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES", "YES");
                }

                    Debug.Log($"{DebugTag} Successfully embedded {frameworkName}");
                }
            }
}
#endif
