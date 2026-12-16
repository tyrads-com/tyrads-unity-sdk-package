namespace TyrAds.Internal.Infrastructure.Encryptor
{
    public static class EncryptorUtils
    {
        public static bool IsKeyValid(string encryptionKey)
        {
            if (string.IsNullOrEmpty(encryptionKey))
            {
                return false;
            }

            return encryptionKey.Length == 32;
        }
    }
}
