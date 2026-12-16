using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Network.Data
{
    public sealed class RestMessageProperties
    {
        public string Endpoint { get; private set; }
        public string Method { get; private set; }
        public string Body { get; private set; }
        public uint TimeoutMs { get; private set; }
        public Dictionary<string, string> Headers { get; private set; }

        public RestMessageProperties(
            string endpoint,
            string method,
            string body,
            Dictionary<string, string> headers,
            uint timeoutMs)
        {
            Endpoint = endpoint;
            Method = method;
            Body = body;
            TimeoutMs = timeoutMs;
            Headers = headers ?? new Dictionary<string, string>();
        }
    }
}
