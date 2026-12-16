using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TyrAds.Internal.Utility
{
    internal static class RectUtils
    {
        public static Rect Expand(this Rect rect, float horizontal, float vertical)
        {
            rect.xMin -= horizontal;
            rect.xMax += horizontal;
            rect.yMin -= vertical;
            rect.yMax += vertical;

            return rect;
        }

        public static bool ContainsPoint(this IReadOnlyList<Rect> clickableRects, Vector2 point)
        {
            return clickableRects.Any(rect => rect.Contains(point));
        }
    }
}
