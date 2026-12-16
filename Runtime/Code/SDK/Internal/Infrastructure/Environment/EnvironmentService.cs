using TyrAds.Internal.Infrastructure.Encryptor;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.Network.Services.Communicator;

namespace TyrAds.Internal.Infrastructure.Environment
{
    internal class EnvironmentService : IEnvironmentService
    {
        private readonly IPayloadEncryptorProvider _payloadEncryptorProvider;

        private EnvironmentConfig _config;

        private IRestCommunicatorService _communicator;

        public string BaseOffersUri { get; private set; }
        public string BaseOffersVersion { get; private set; }

        public EnvironmentService(IPayloadEncryptorProvider payloadEncryptorProvider, EnvironmentConfig config)
        {
            _payloadEncryptorProvider = payloadEncryptorProvider;
            ApplyEnvironmentConfig(config);
        }

        public IRestCommunicatorService GetCommunicator()
        {
            return _communicator;
        }

        public void SetEnvironment(EnvironmentConfig config)
        {
            if (_config.Equals(config))
            {
                return;
            }

            Dispose();
            ApplyEnvironmentConfig(config);
        }

        public void Dispose()
        {
            _communicator?.Dispose();
            _communicator = null;
        }

        private void ApplyEnvironmentConfig(EnvironmentConfig config)
        {
            _config = config;
            CreateCommunicator();
            SetOffersUri(_config.OffersUri);
            SetOffersVersion(_config.OffersVersion);
        }

        private void CreateCommunicator()
        {
            string baseUrl = _config.BaseApiUri;

            _communicator = new RestCommunicatorService(
                baseUrl,
                _payloadEncryptorProvider,
                _config.RequestsDefaultTimeoutMs);

            TyrLog.Debug($"Initialized environment communicator with: {baseUrl}", LogTag.Core);
        }

        private void SetOffersUri(string baseUrl)
        {
            BaseOffersUri = baseUrl;
        }

        private void SetOffersVersion(string version)
        {
            if (string.IsNullOrWhiteSpace(version))
            {
                BaseOffersVersion = string.Empty;
                return;
            }

            BaseOffersVersion = version;
        }
    }
}
