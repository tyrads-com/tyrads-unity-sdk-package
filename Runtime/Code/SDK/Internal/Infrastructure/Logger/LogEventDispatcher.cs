using System;
using System.Threading;
using TyrAds.Data;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Logger
{
    /// <summary>
    /// Delivers log entries to <see cref="TyrSDKLogs.LogReceived" /> subscribers. Each subscriber runs in its own
    /// try/catch, always on the Unity main thread, and an entry logged by a subscriber while it handles another entry is
    /// not delivered again, so a subscriber that calls back into the SDK cannot loop.
    /// </summary>
    internal static class LogEventDispatcher
    {
        private const string HandlerFailedMessage = "[TyrAds] A TyrSDKLogs.LogReceived handler threw an exception.";

        private static readonly SendOrPostCallback _dispatchCallback = DispatchPosted;

        [ThreadStatic] private static bool _isDispatching;

        private static SynchronizationContext _mainThreadContext;
        private static int _mainThreadId = -1;

        internal static event Action<TyrLogEntry> LogReceived;

        /// <summary>True when at least one subscriber exists. Check it before building an entry.</summary>
        internal static bool HasSubscribers => LogReceived != null;

        internal static void Reset()
        {
            LogReceived = null;
            _mainThreadContext = null;
            _mainThreadId = -1;
        }

        /// <summary>Remembers the main thread. Call from the main thread during SDK start-up.</summary>
        internal static void CaptureMainThread()
        {
            _mainThreadContext = SynchronizationContext.Current;
            _mainThreadId = Thread.CurrentThread.ManagedThreadId;
        }

        internal static void Publish(TyrLogEntry entry)
        {
            if (LogReceived == null)
            {
                return;
            }

            bool isOffMainThread = _mainThreadContext != null && Thread.CurrentThread.ManagedThreadId != _mainThreadId;

            if (isOffMainThread)
            {
                _mainThreadContext.Post(_dispatchCallback, entry);
                return;
            }

            Dispatch(entry);
        }

        private static void Dispatch(TyrLogEntry entry)
        {
            Action<TyrLogEntry> handlers = LogReceived;

            if (handlers == null || _isDispatching)
            {
                return;
            }

            _isDispatching = true;

            try
            {
                foreach (Delegate handler in handlers.GetInvocationList())
                {
                    try
                    {
                        ((Action<TyrLogEntry>)handler).Invoke(entry);
                    }
                    catch (Exception exception)
                    {
                        Debug.unityLogger.Log(LogType.Error, HandlerFailedMessage);
                        Debug.unityLogger.LogException(exception);
                    }
                }
            }
            finally
            {
                _isDispatching = false;
            }
        }

        private static void DispatchPosted(object state)
        {
            Dispatch((TyrLogEntry)state);
        }
    }
}
