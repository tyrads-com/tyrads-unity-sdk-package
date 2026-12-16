using System;

namespace TyrAds.Internal.Utility
{
    internal static class EventExtension
    {
        public static void TryToCall(this Action action)
        {
            action?.Invoke();
        }

        public static void TryToCall<T>(this Action<T> action, T arg)
        {
            action?.Invoke(arg);
        }

        public static void TryToCall<T, TK>(this Action<T, TK> action, T arg1, TK arg2)
        {
            action?.Invoke(arg1, arg2);
        }
    }
}
