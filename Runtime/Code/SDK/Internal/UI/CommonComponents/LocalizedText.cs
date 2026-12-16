using TyrAds.Internal.Infrastructure;
using TyrAds.Internal.Infrastructure.Services.Localization;
using TyrAds.Internal.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace TyrAds.Internal.UI.CommonComponents
{
    internal class LocalizedText : MonoBehaviour
    {
        [SerializeField] private string key;

        protected ILocalizationProvider LocalizationProvider;
        protected Text UIText;

        private string _placeholderValue;

        protected virtual void Start()
        {
            LocalizationProvider = ServicesLocator.Container.Single<ILocalizationProvider>();

            if (LocalizationProvider != null)
            {
                LocalizationProvider.LanguageChanged += OnUpdateLanguage;
            }

            UIText = GetComponent<Text>();
            UpdateText();
        }

        private void OnEnable()
        {
            UpdateText();
        }

        private void OnDestroy()
        {
            if (LocalizationProvider != null)
            {
                LocalizationProvider.LanguageChanged -= OnUpdateLanguage;
            }
        }

        public void SetPlaceholderValue(string placeholderValue)
        {
            _placeholderValue = placeholderValue;

            UpdateText();
        }

        protected virtual void UpdateText()
        {
            if (UIText == null)
            {
                return;
            }

            string localizedText = GetLocalizedValue();

            if (string.IsNullOrEmpty(localizedText))
            {
                return;
            }

            UIText.text = localizedText;
        }

        protected string GetLocalizedValue()
        {
            if (LocalizationProvider == null)
            {
                return string.Empty;
            }

            string localizedText = LocalizationProvider.GetLocalizedText(key);

            if (_placeholderValue != null)
            {
                localizedText = localizedText.ReplacePlaceholder(_placeholderValue);
            }

            return localizedText;
        }

        private void OnUpdateLanguage()
        {
            UpdateText();
        }
    }
}
