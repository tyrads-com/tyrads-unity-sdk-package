using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Account;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Campaigns;
using TyrAds.Internal.Infrastructure.Network.Contracts.Data.Initialization;
using TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters;
using TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Account;
using TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Campaigns;
using TyrAds.Internal.Infrastructure.Network.Contracts.JsonConverters.Initialization;

namespace TyrAds.Internal.Infrastructure.Initializer
{
    internal static class JsonConvertersRegistrator
    {
        public static void RegisterConverters()
        {
            RegisterInitializationConverter();
            RegisterAccountConverter();
            RegisterCampaignsConverter();
        }

        private static void RegisterInitializationConverter()
        {
            JsonConverter.Register(new AccountInfoConverter());
            JsonConverter.Register(new AppInfoConverter());
            JsonConverter.Register(new InitializeDataConverter());
            JsonConverter.Register(new TyrResponseConverter<InitializeData>());
        }

        private static void RegisterAccountConverter()
        {
            JsonConverter.Register(new CurrencyConverter());
            JsonConverter.Register(new CurrencySaleConverter());
            JsonConverter.Register(new CurrencySaleContainerConverter());
            JsonConverter.Register(new TyrResponseConverter<CurrencySaleContainer>());
        }

        private static void RegisterCampaignsConverter()
        {
            JsonConverter.Register(new CampaignActivatedConverter());
            JsonConverter.Register(new CampaignConverter());
            JsonConverter.Register(new CampaignPayoutConverter());
            JsonConverter.Register(new AppDataConverter());
            JsonConverter.Register(new ValidityConverter());
            JsonConverter.Register(new TrackingDataConverter());
            JsonConverter.Register(new CreativeDataConverter());
            JsonConverter.Register(new CreativePackConverter());
            JsonConverter.Register(new CreativeItemDataConverter());
            JsonConverter.Register(new ActivatedCampaignGroupConverter());
            JsonConverter.Register(new ActiveCampaignConverter());
            JsonConverter.Register(new PayoutInfoConverter());
            JsonConverter.Register(new LimitedTimeEventConverter());
            JsonConverter.Register(new ArrayConverter<Campaign>());
            JsonConverter.Register(new ArrayConverter<ActivatedCampaignGroup>());
            JsonConverter.Register(new TyrResponseConverter<Campaign[]>());
            JsonConverter.Register(new TyrResponseConverter<ActivatedCampaignGroup[]>());
            JsonConverter.Register(new TyrResponseConverter<CampaignActivated>());
        }
    }
}
