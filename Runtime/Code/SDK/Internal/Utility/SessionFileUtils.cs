using System;
using System.IO;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using UnityEngine;

namespace TyrAds.Internal.Utility
{
    internal static class SessionFileUtils
    {
        private static readonly string _tyrSDKSessionFilePattern = string.Format(
            AssetsPath.TyrSDKSessionFileNameTemplate,
            "*");

        public static void DeleteSessionFiles(string ignoreFileName = "")
        {
            try
            {
                string[] files = Directory.GetFiles(Application.persistentDataPath, _tyrSDKSessionFilePattern);

                foreach (string file in files)
                {
                    if (!string.IsNullOrEmpty(ignoreFileName) && file.EndsWith(ignoreFileName))
                    {
                        continue;
                    }

                    File.Delete(file);

                    if (TyrLog.IsTraceEnabled)
                    {
                        TyrLog.Debug($"Deleted old settings file: {file}", LogTag.Storage);
                    }
                }
            }
            catch (Exception e)
            {
                TyrLog.Error($"Failed to delete old session files: {e.Message}", LogTag.Storage);
            }
        }
    }
}
