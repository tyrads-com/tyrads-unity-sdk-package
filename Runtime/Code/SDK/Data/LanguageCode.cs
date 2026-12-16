using UnityEngine;

// ReSharper disable MemberCanBePrivate.Global

namespace TyrAds.Data
{
    public static class LanguageCode
    {
        public const string English = "en";
        public const string Arabic = "ar";
        public const string Czech = "cs";
        public const string Danish = "da";
        public const string German = "de";
        public const string Greek = "el";
        public const string Spanish = "es";
        public const string Finnish = "fi";
        public const string French = "fr";
        public const string Hebrew = "he";
        public const string Hungarian = "hu";
        public const string Indonesian = "id";
        public const string Italian = "it";
        public const string Japanese = "ja";
        public const string Korean = "ko";
        public const string Dutch = "nl";
        public const string Polish = "pl";
        public const string Portuguese = "pt";
        public const string Russian = "ru";
        public const string Swedish = "sv";
        public const string Thai = "th";
        public const string Turkish = "tr";
        public const string Vietnamese = "vi";
        public const string ChineseSimplified = "zh-Hans-CN";

        public static string GetLanguageCodeBasedSystemLanguage()
        {
            return Application.systemLanguage switch
            {
                SystemLanguage.English => English,
                SystemLanguage.Arabic => Arabic,
                SystemLanguage.Czech => Czech,
                SystemLanguage.Danish => Danish,
                SystemLanguage.German => German,
                SystemLanguage.Greek => Greek,
                SystemLanguage.Spanish => Spanish,
                SystemLanguage.Finnish => Finnish,
                SystemLanguage.French => French,
                SystemLanguage.Hebrew => Hebrew,
                SystemLanguage.Hungarian => Hungarian,
                SystemLanguage.Indonesian => Indonesian,
                SystemLanguage.Italian => Italian,
                SystemLanguage.Japanese => Japanese,
                SystemLanguage.Korean => Korean,
                SystemLanguage.Dutch => Dutch,
                SystemLanguage.Polish => Polish,
                SystemLanguage.Portuguese => Portuguese,
                SystemLanguage.Russian => Russian,
                SystemLanguage.Swedish => Swedish,
                SystemLanguage.Thai => Thai,
                SystemLanguage.Turkish => Turkish,
                SystemLanguage.Vietnamese => Vietnamese,
                SystemLanguage.ChineseSimplified => ChineseSimplified,
                _ => English,
            };
        }
    }
}
