using System;

namespace TyrAds.Internal.Infrastructure.Network.Contracts
{
    [Serializable]
    internal class TyrResponse<T> where T : class
    {
        public int code;
        public T data;
        public string message;
    }
}
