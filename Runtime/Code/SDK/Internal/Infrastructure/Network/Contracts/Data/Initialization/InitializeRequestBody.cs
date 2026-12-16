using System;
using TyrAds.Data;

// ReSharper disable InconsistentNaming

namespace TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization
{
    [Serializable]
    internal class InitializeRequestBody
    {
        public string platform;
        public string identifierType;
        public string identifier;
        public string publisherUserId;
        public string email;
        public string phoneNumber;
        public string sub1;
        public string sub2;
        public string sub3;
        public string sub4;
        public string sub5;
        public string userGroup;
        public string mediaSourceName;
        public string mediaSourceId;
        public string mediaSubSourceId;
        public string mediaAdsetName;
        public string mediaAdsetId;
        public string mediaCreativeName;
        public string mediaCreativeId;
        public string mediaCampaignName;
        public string devicePushToken;
        public DeviceData deviceData;
        public int? age;
        public int? engagementId;
        public int? gender;
        public bool? incentivized;

        public void AddUserInfo(TyradsUserInfo tyradsUserInfo)
        {
            if (tyradsUserInfo == null)
            {
                return;
            }

            email = tyradsUserInfo.UserEmail;
            phoneNumber = tyradsUserInfo.UserPhoneNumber;
            userGroup = tyradsUserInfo.UserGroup;

            if (tyradsUserInfo.UserAge > 0)
            {
                age = (int)tyradsUserInfo.UserAge;
            }

            if (tyradsUserInfo.UserGender != UserGender.Undefined)
            {
                gender = (int)tyradsUserInfo.UserGender;
            }
        }

        public void AddMediaSourceInfo(TyradsMediaSourceInfo tyradsMediaSourceInfo)
        {
            if (tyradsMediaSourceInfo == null)
            {
                return;
            }

            sub1 = tyradsMediaSourceInfo.Sub1;
            sub2 = tyradsMediaSourceInfo.Sub2;
            sub3 = tyradsMediaSourceInfo.Sub3;
            sub4 = tyradsMediaSourceInfo.Sub4;
            sub5 = tyradsMediaSourceInfo.Sub5;

            mediaSourceName = tyradsMediaSourceInfo.MediaSourceName;
            mediaSourceId = tyradsMediaSourceInfo.MediaSourceId;
            mediaSubSourceId = tyradsMediaSourceInfo.MediaSubSourceId;
            incentivized = tyradsMediaSourceInfo.Incentivized;

            mediaAdsetName = tyradsMediaSourceInfo.MediaAdsetName;
            mediaAdsetId = tyradsMediaSourceInfo.MediaAdsetId;
            mediaCreativeName = tyradsMediaSourceInfo.MediaCreativeName;
            mediaCreativeId = tyradsMediaSourceInfo.MediaCreativeId;
            mediaCampaignName = tyradsMediaSourceInfo.MediaCampaignName;
        }

        public void AddEngagementInfo(TyradsEngagementInfo engagementInfo)
        {
            if (engagementInfo == null)
            {
                return;
            }

            engagementId = engagementInfo.EngagementId;
        }
    }
}
