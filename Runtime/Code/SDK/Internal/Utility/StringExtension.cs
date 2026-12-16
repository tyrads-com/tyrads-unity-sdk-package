using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace TyrAds.Internal.Utility
{
    public static class StringExtension
    {
        private const string PlaceholderPattern = @"\{([^}]*)\}";

        public static string ReplacePlaceholder(this string input, string newValue)
        {
            return string.IsNullOrEmpty(input)
                ? input
                : Regex.Replace(input, PlaceholderPattern, newValue);
        }

        public static string Sha256Hex(this string input)
        {
            using SHA256 sha = SHA256.Create();
            byte[] bytes = Encoding.UTF8.GetBytes(input);
            byte[] hash = sha.ComputeHash(bytes);
            StringBuilder sb = new(hash.Length * 2);

            foreach (byte element in hash)
            {
                sb.Append(element.ToString("x2", CultureInfo.InvariantCulture));
            }

            return sb.ToString();
        }
    }
}
