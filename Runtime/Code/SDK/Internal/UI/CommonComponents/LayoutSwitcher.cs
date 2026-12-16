using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.Services.OrientationObserver;
using TyrAds.Internal.UI.CommonComponents.Data;
using UnityEngine;

namespace TyrAds.Internal.UI.CommonComponents
{
#if CHANGE_LAYOUT_IN_EDIT_MODE
    [ExecuteInEditMode]
#endif
    internal class LayoutSwitcher : MonoBehaviour
    {
        [SerializeField] private LayoutProfile portrait;
        [SerializeField] private LayoutProfile landscape;

        private IOrientationService _orientationService;
        private RectTransform _rect;

        private RectTransform Rect
        {
            get
            {
                if (_rect == null)
                {
                    _rect = GetComponent<RectTransform>();
                }

                return _rect;
            }
        }

        private void Start()
        {
            if (!Application.isPlaying)
            {
                return;
            }

            _orientationService = ServicesLocator.Container.Single<IOrientationService>();

            if (_orientationService == null)
            {
                return;
            }

            _orientationService.OrientationUpdated += OnOrientationUpdated;

            OnOrientationUpdated();
        }

        private void OnDestroy()
        {
            if (_orientationService != null)
            {
                _orientationService.OrientationUpdated -= OnOrientationUpdated;
            }
        }

        [ContextMenu("ApplyPortrait")]
        public void ApplyPortrait()
        {
            Apply(portrait);
        }

        [ContextMenu("ApplyLandscape")]
        public void ApplyLandscape()
        {
            Apply(landscape);
        }

        private void Apply(LayoutProfile profile)
        {
            RectTransform rect = Rect;
            profile.ApplyTo(rect);
        }

        private void OnOrientationUpdated()
        {
            bool isLandscape = _orientationService is { IsPortraitMode: false, };
            LayoutProfile layoutProfile = isLandscape ? landscape : portrait;
            Apply(layoutProfile);
        }

#if CHANGE_LAYOUT_IN_EDIT_MODE
        private bool? _isPortraitMode;

        private void OnRectTransformDimensionsChange()
        {
            bool isPortraitMode = Screen.height > Screen.width;

            if (_isPortraitMode == isPortraitMode)
            {
                return;
            }

            _isPortraitMode = isPortraitMode;
            LayoutProfile layoutProfile = isPortraitMode ? portrait : landscape;
            Apply(layoutProfile);
        }
#endif
    }
}
