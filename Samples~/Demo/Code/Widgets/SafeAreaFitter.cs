using UnityEngine;

namespace TyrAds.Demo.Widgets
{
    public class SafeAreaFitter : MonoBehaviour
    {
        private Rect _applied;
        private Vector2Int _appliedScreen;

        private void Update()
        {
            Rect safe = Screen.safeArea;
            Vector2Int screen = new(Screen.width, Screen.height);

            if (safe == _applied && screen == _appliedScreen)
            {
                return;
            }

            _applied = safe;
            _appliedScreen = screen;

            if (screen.x <= 0 || screen.y <= 0)
            {
                return;
            }

            RectTransform rect = (RectTransform)transform;
            rect.anchorMin = new Vector2(safe.xMin / screen.x, safe.yMin / screen.y);
            rect.anchorMax = new Vector2(safe.xMax / screen.x, safe.yMax / screen.y);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }
}
