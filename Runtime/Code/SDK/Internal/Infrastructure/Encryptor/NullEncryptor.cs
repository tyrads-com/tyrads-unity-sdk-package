namespace TyrAds.Internal.Infrastructure.Encryptor
{
    internal class NullEncryptor : IPayloadEncryptor
    {
        public string Encrypt(string plaintext)
        {
            return plaintext;
        }

        public string Decrypt(string encryptedJson)
        {
            return encryptedJson;
        }
    }
}
