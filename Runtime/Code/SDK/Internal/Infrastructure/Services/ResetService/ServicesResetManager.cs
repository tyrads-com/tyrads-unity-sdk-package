using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Services.ResetService
{
    internal class ServicesResetManager : IServicesResetManager
    {
        private readonly List<IResettable> _servicesForReset = new();

        public void Reset()
        {
            foreach (IResettable service in _servicesForReset)
            {
                service?.Reset();
            }
        }

        public void RegisterService(IResettable service)
        {
            _servicesForReset.Add(service);
        }

        public void UnregisterService(IResettable service)
        {
            _servicesForReset.Remove(service);
        }

        public void Dispose()
        {
            _servicesForReset.Clear();
        }
    }
}
