namespace TyrAds.Internal.Infrastructure.Encryptor
{
    internal interface IPayloadEncryptorProvider : IService
    {
        IPayloadEncryptor GetEncryptor();
    }
}
