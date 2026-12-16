namespace TyrAds.Internal.Infrastructure.Encryptor
{
    internal interface IPayloadEncryptor
    {
        string Encrypt(string plaintext);
        string Decrypt(string encryptedJson);
    }
}
