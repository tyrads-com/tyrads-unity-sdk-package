using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using TyrAds.Internal.Infrastructure.Logger;
using TyrAds.Internal.Infrastructure.PlatformPlugins;
using TyrAds.Internal.Infrastructure.Services.PushNotification;
using TyrAds.Internal.Infrastructure.Services.StaticData;

namespace TyrAds.Internal.Infrastructure.Services.NativePluginFactory
{
    internal abstract class NativePluginFactory
    {
        private static NativePluginFactory _cachedFactory;

        protected abstract INativePlugin CreateImplementation(
            IStaticDataService staticDataService,
            IPushNotificationService pushNotificationService);

        public static INativePlugin CreatePlugin(
            IStaticDataService staticDataService,
            IPushNotificationService pushNotificationService)
        {
            try
            {
                NativePluginFactory factory = TryGetFactory();

                if (factory != null)
                {
                    return factory.CreateImplementation(staticDataService, pushNotificationService);
                }
            }
            catch (Exception ex)
            {
                TyrLog.Exception(
                    $"Failed to create native plugin, falling back to {nameof(EditorPlugin)}: {ex.Message}",
                    ex,
                    LogTag.Core);
            }

            TyrLog.Verbose($"Create default: {nameof(EditorPlugin)}", LogTag.Core);
            return new EditorPlugin(staticDataService);
        }

        private static NativePluginFactory TryGetFactory()
        {
            if (_cachedFactory != null)
            {
                return _cachedFactory;
            }

            Type baseType = typeof(NativePluginFactory);
            Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();

            Type factoryType = assemblies
                .SelectMany(SelectTypes)
                .FirstOrDefault(type =>
                    type != null &&
                    type != baseType &&
                    baseType.IsAssignableFrom(type) &&
                    !type.IsAbstract);

            if (factoryType != null)
            {
                TyrLog.Verbose($"Create based native factory type: {factoryType.Name}", LogTag.Core);
                _cachedFactory = (NativePluginFactory)Activator.CreateInstance(factoryType);
                return _cachedFactory;
            }

            TyrLog.Verbose("No platform-specific factory found, will use default implementations", LogTag.Core);
            return null;
        }

        private static IEnumerable<Type> SelectTypes(Assembly assembly)
        {
            try
            {
                return assembly.GetTypes();
            }
            catch (ReflectionTypeLoadException exception)
            {
                return exception.Types.Where(t => t != null);
            }
        }
    }
}
