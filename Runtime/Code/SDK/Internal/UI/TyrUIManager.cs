using UnityEngine;

namespace TyrAds.Internal.UI
{
    internal class TyrUIManager : MonoBehaviour
    {
        [SerializeField] private Transform overlayLayer;
        [SerializeField] private Transform popupLayer;

        public Transform OverlayLayer => overlayLayer;
        public Transform PopupLayer => popupLayer;
    }
}
