using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.CommonComponents
{
    internal class ColorApplier : MonoBehaviour
    {
        [SerializeField] private Graphic[] renderers;
        [SerializeField] private Color defaultColor = Color.white;

        public void UpdatePremiumColor(Color? newColor)
        {
            Color color = newColor ?? defaultColor;

            foreach (Graphic graphic in renderers)
            {
                if (graphic == null)
                {
                    continue;
                }

                graphic.color = color;
            }
        }
    }
}
