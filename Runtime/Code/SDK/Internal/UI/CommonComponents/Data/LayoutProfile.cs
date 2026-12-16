using System;
using UnityEngine;

namespace TyrAds.Internal.UI.CommonComponents.Data
{
    [Serializable]
    internal class LayoutProfile
    {
        [SerializeField] private bool useAnchor = true;
        [SerializeField] private Vector2 anchorMin;
        [SerializeField] private Vector2 anchorMax;
        [SerializeField] private bool useScale;
        [SerializeField] private Vector3 scale = Vector3.one;

        public void ApplyTo(RectTransform rect)
        {
            if (useAnchor)
            {
                rect.anchorMin = anchorMin;
                rect.anchorMax = anchorMax;
            }

            if (useScale)
            {
                rect.localScale = scale;
            }
        }
    }
}
