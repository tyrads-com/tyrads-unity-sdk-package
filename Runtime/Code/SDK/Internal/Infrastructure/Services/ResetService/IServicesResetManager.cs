namespace TyrAds.Internal.Infrastructure.Services.ResetService
{
    internal interface IServicesResetManager : IService
    {
        void Reset();
        void RegisterService(IResettable service);
        void UnregisterService(IResettable service);
    }
}
