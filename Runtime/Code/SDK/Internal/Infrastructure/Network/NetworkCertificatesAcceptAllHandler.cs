using UnityEngine.Networking;

namespace TyrAds.Internal.Infrastructure.Network
{
    /**
     * Bypasses TLS certificate validation. Only used in development/editor builds (Debug.isDebugBuild == true).
     * Shouldn't be used in production builds.
     */
    internal class NetworkCertificatesAcceptAllHandler : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData)
        {
            return true;
        }
    }
}
