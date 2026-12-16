using System.Collections.Generic;

namespace TyrAds.Internal.Infrastructure.Network.Data
{
    internal abstract class BaseRequest : IRequest
    {
        protected readonly Dictionary<string, string> Headers;

        protected BaseRequest(Dictionary<string, string> headers)
        {
            Headers = headers ?? new Dictionary<string, string>();
        }

        public abstract HttpMethodType GetRequestType();
        public abstract string GetPopulatedPath();

        public virtual object GetBody()
        {
            return null;
        }

        public Dictionary<string, string> GetHeaders()
        {
            return Headers;
        }
    }
}
