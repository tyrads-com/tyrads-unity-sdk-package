using TyrAds.Internal.Infrastructure.Network.Data;
using UnityEditor;
using UnityEngine;

namespace TyrAds.Editor.EditorWindows.Pages
{
    internal class AboutPageDrawer
    {
        private const string HelpfulLinksSubtitle = "Helpful Links:";
        private const string TermsOfServiceButtonText = "Terms and Conditions";
        private const string PrivacyPolicyButtonText = "Privacy Policy";

        public void DrawAboutPage()
        {
            GUILayout.Label(HelpfulLinksSubtitle, EditorStyles.boldLabel);

            if (GUILayout.Button(TermsOfServiceButtonText, EditorStyles.linkLabel))
            {
                Application.OpenURL(NetworkConstants.TermsOfService);
            }

            if (GUILayout.Button(PrivacyPolicyButtonText, EditorStyles.linkLabel))
            {
                Application.OpenURL(NetworkConstants.PrivacyPolicy);
            }
        }
    }
}
