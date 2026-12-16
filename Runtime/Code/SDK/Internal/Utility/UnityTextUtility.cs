using System.Text.RegularExpressions;

namespace TyrAds.Internal.Utility
{
    internal static class UnityTextUtility
    {
        private const string ColorTagTemplate = "<color=#{0}>{1}</color>";

        public static string ReplaceLinkTextWithColor(
            this string plainVisibleText,
            string htmlStringRGB,
            string message)
        {
            if (string.IsNullOrEmpty(message))
            {
                return plainVisibleText;
            }

            string colorizedText = string.Format(ColorTagTemplate, htmlStringRGB, message);
            plainVisibleText = plainVisibleText.Replace(message, colorizedText);

            return plainVisibleText;
        }

        public static string GetPlainVisibleText(this string text)
        {
            return string.IsNullOrEmpty(text)
                ? string.Empty
                : Regex.Replace(text, "<.*?>", string.Empty);
        }

        public static string GetPlainRenderableText(this string text)
        {
            return string.IsNullOrEmpty(text)
                ? string.Empty
                : Regex.Replace(text.GetPlainVisibleText(), @"[^\p{L}\p{N}]+", string.Empty);
        }
    }
}
