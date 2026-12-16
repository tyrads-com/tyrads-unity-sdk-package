using System;
using System.Threading;
using System.Threading.Tasks;

// ReSharper disable UnusedMember.Global

namespace TyrAds.Internal.Utility
{
    internal static class Awaiter
    {
        private static SynchronizationContext _unityContext;
        private static int _mainThreadId;

        public static bool IsMainThread => Thread.CurrentThread.ManagedThreadId == _mainThreadId;

        public static void Initialize()
        {
            CaptureContext();
        }

        public static Task SwitchToMainThread()
        {
            if (IsMainThread)
            {
                return Task.CompletedTask;
            }

            TaskCompletionSource<bool> tcs = new();
            _unityContext.Post(_ => tcs.SetResult(true), null);

            return tcs.Task;
        }

        public static Task RunOnMainThread(Action action)
        {
            if (IsMainThread)
            {
                action();
                return Task.CompletedTask;
            }

            TaskCompletionSource<bool> tcs = new();

            _unityContext.Post(
                _ =>
                {
                    try
                    {
                        action();
                        tcs.SetResult(true);
                    }
                    catch (Exception ex)
                    {
                        tcs.SetException(ex);
                    }
                },
                null);

            return tcs.Task;
        }

        private static void CaptureContext()
        {
            _unityContext = SynchronizationContext.Current;
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }
    }
}
