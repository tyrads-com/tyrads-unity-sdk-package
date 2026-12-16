using System.Collections.Concurrent;
using TyrAds.Internal.Infrastructure.Services.Session;

namespace TyrAds.Internal.Infrastructure.Encryptor
{
    internal class PayloadEncryptorProvider : IPayloadEncryptorProvider
    {
        private readonly ConcurrentDictionary<string, IPayloadEncryptor> _encryptors = new();
        private readonly IPayloadEncryptor _noEncryptor = new NullEncryptor();
        private readonly ISessionProvider _sessionProvider;

        public PayloadEncryptorProvider(ISessionProvider sessionProvider)
        {
            _sessionProvider = sessionProvider;
        }

        public IPayloadEncryptor GetEncryptor()
        {
            string encryptionKey = _sessionProvider.GetEncryptionKey();

            if (string.IsNullOrEmpty(encryptionKey) || !EncryptorUtils.IsKeyValid(encryptionKey))
            {
                return _noEncryptor;
            }

            return _encryptors.GetOrAdd(encryptionKey, key => new PayloadEncryptor(key));
        }

        public void Dispose()
        {
            ClearCache();
        }

        public void ClearCache()
        {
            _encryptors.Clear();
        }
    }
}
