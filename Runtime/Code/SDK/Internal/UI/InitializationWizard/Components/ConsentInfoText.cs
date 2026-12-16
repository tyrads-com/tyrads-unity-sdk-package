using System;
using TyrAds.Internal.Infrastructure.Network.Data;
using TyrAds.Internal.UI.CommonComponents;

namespace TyrAds.Internal.UI.InitializationWizard.Components
{
    internal class ConsentInfoText : LocalizedText
    {
        protected override void UpdateText()
        {
            base.UpdateText();

            if (UIText == null)
            {
                return;
            }

            string localizedText = UIText.text;
            int privacyUrlStartPos = localizedText.IndexOf(NetworkConstants.PrivacyPolicy, StringComparison.Ordinal);

            if (privacyUrlStartPos < 0)
            {
                return;
            }

            int removeCharsCount = localizedText.Length - privacyUrlStartPos;
            string fixedLocalizedText = localizedText.Remove(privacyUrlStartPos, removeCharsCount);
            UIText.text = fixedLocalizedText;
        }
    }
}
