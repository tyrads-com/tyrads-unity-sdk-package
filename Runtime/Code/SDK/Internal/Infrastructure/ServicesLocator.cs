using System;
using System.Collections.Generic;
using TyrAds.Internal.Infrastructure.Logger;

namespace TyrAds.Internal.Infrastructure
{
    internal class ServicesLocator
    {
        private static ServicesLocator _container;
        private readonly Dictionary<Type, IService> _services = new();

        public static ServicesLocator Container => _container ??= new ServicesLocator();

        public void RegisterSingle<TService>(TService implementation) where TService : IService
        {
            Type type = typeof(TService);
            _services[type] = implementation;
        }

        public TService Single<TService>() where TService : IService
        {
            if (_services.TryGetValue(typeof(TService), out IService service))
            {
                return (TService)service;
            }

            TyrLog.Error($"Service of type {typeof(TService)} has not registered yet.", nameof(ServicesLocator));
            return default;
        }

        public void DisposeAll()
        {
            TyrLog.Verbose("Dispose all services", LogTag.Core);

            foreach (KeyValuePair<Type, IService> kv in _services)
            {
                if (kv.Value is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }

            _services.Clear();
        }
    }
}
