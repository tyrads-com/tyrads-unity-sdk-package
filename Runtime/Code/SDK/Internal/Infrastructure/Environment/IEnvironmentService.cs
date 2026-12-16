using TyrAds.Internal.Infrastructure.Network.Services.Communicator;

namespace TyrAds.Internal.Infrastructure.Environment
{
    internal interface IEnvironmentService : IService
    {
        string BaseOffersUri { get; }
        string BaseOffersVersion { get; }
        IRestCommunicatorService GetCommunicator();
        void SetEnvironment(EnvironmentConfig config);
    }
}
