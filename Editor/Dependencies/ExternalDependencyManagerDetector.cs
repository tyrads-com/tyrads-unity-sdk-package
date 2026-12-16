using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TyrAds.Editor.Dependencies
{
    /// <summary>
    /// Detects External Dependency Manager for Unity (EDM4U) whether it was installed as a UPM package
    /// or imported into Assets as a .unitypackage. Detection is by assembly name, so the SDK keeps
    /// no compile-time reference to EDM4U.
    /// </summary>
    internal static class ExternalDependencyManagerDetector
    {
        private const string JarResolverAssemblyName = "Google.JarResolver";
        private const string VersionHandlerAssemblyName = "Google.VersionHandler";

        public static bool IsInstalled()
        {
            IEnumerable<string> loadedAssemblyNames = AppDomain.CurrentDomain
                .GetAssemblies()
                .Select(GetAssemblyName);

            return IsInstalled(loadedAssemblyNames);
        }

        public static bool IsInstalled(IEnumerable<string> assemblyNames)
        {
            foreach (string assemblyName in assemblyNames)
            {
                if (assemblyName == JarResolverAssemblyName || assemblyName == VersionHandlerAssemblyName)
                {
                    return true;
                }
            }

            return false;
        }

        private static string GetAssemblyName(Assembly assembly)
        {
            return assembly.GetName().Name;
        }
    }
}
