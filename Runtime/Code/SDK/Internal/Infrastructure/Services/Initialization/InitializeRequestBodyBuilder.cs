using TyrAds.Data;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.PlatformPlugins.Data;
using TyrAds.Internal.Infrastructure.Services.StaticData;
using UnityEngine;

namespace TyrAds.Internal.Infrastructure.Services.Initialization
{
    internal class InitializeRequestBodyBuilder : IInitializeRequestBodyBuilder
    {
        private readonly IStaticDataService _staticDataService;

        public InitializeRequestBodyBuilder(IStaticDataService staticDataService)
        {
            _staticDataService = staticDataService;
        }

        public InitializeRequestBody Build(
            LoginData loginData,
            PlatformInitializationData platformData,
            TyradsMediaSourceInfo mediaSourceInfo)
        {
            AdvertisingId advertisingId = platformData.AdvertisingId;

            string userId = string.IsNullOrEmpty(loginData.UserId)
                ? _staticDataService.UserId ?? string.Empty
                : loginData.UserId;

            string devicePushNotificationToken = string.IsNullOrEmpty(platformData.PushNotificationToken)
                ? null
                : platformData.PushNotificationToken;

            InitializeRequestBody requestDto = new()
            {
                deviceData = platformData.DeviceData,
                publisherUserId = userId,
                identifier = advertisingId.Id,
                identifierType = advertisingId.Type,
                platform = GetPlatform(),
                devicePushToken = devicePushNotificationToken,
            };

            requestDto.AddUserInfo(loginData.UserInfo);
            requestDto.AddMediaSourceInfo(mediaSourceInfo);
            requestDto.AddEngagementInfo(loginData.EngagementInfo);

            return requestDto;
        }

        private static string GetPlatform()
        {
            return Application.platform switch
            {
                RuntimePlatform.Android => TyrConstants.Common.PlatformAndroid,
                RuntimePlatform.IPhonePlayer => TyrConstants.Common.PlatformIOS,
                _ => TyrConstants.Common.PlatformWeb,
            };
        }
    }
}
