using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using TyrAds.Internal.Infrastructure.Logger;
using UnityEngine;

namespace TyrAds.Internal.Utility
{
    internal static class TaskExtensions
    {
        public static async void Forget(
            this Task task,
            [CallerMemberName] string memberName = "",
            [CallerFilePath] string filePath = "",
            [CallerLineNumber] int lineNumber = 0)
        {
            try
            {
                await task.ConfigureAwait(false);
            }
            catch (TaskCanceledException)
            {
            }
            catch (Exception ex)
            {
                string message = $"Task execution faulted: {ex.Message}.";

                if (Application.isEditor)
                {
                    string callerStack = new StackTrace(1, true).ToString();

                    message =
                        $"{message}\nCaller: {memberName} ({filePath}:{lineNumber})\nCaller stack:\n{callerStack}";
                }

                TyrLog.Exception(message, ex, LogTag.Core);
            }
        }
    }
}
