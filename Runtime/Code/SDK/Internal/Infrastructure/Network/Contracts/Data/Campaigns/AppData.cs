using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns
{
    [Serializable]
    internal class AppData
    {
        public int id;
        public string title;
        public string packageName;
        public float rating;
        public string previewUrl;
        public string shortDescription;
        public string store;
        public string storeCategory;
        public string thumbnail;
    }
}
