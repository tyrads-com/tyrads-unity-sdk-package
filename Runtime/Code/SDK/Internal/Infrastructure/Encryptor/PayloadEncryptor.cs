using System;
using System.Text;
using Org.BouncyCastle.Crypto.Engines;
using Org.BouncyCastle.Crypto.Modes;
using Org.BouncyCastle.Crypto.Parameters;
using Org.BouncyCastle.Security;
using TyrAds.Internal.Infrastructure.JsonSerializer;
using TyrAds.Internal.Infrastructure.Logger;

namespace TyrAds.Internal.Infrastructure.Encryptor
{
    internal class PayloadEncryptor : IPayloadEncryptor
    {
        private const int NonceSize = 12; // 96 bits for IV
        private const int MacSize = 16; // 128 bits for GCM tag

        private readonly byte[] _encryptionKey;

        public PayloadEncryptor(string encryptionKey)
        {
            _encryptionKey = Encoding.UTF8.GetBytes(encryptionKey);
        }

        public string Encrypt(string plaintext)
        {
            EncryptedPayload payload = EncryptToPayload(plaintext);

            return payload?.ToJson();
        }

        public string Decrypt(string encryptedJson)
        {
            EncryptedPayload payload = JsonConverter.FromJson<EncryptedPayload>(encryptedJson);

            return DecryptFromPayload(payload);
        }

        private EncryptedPayload EncryptToPayload(string plaintext)
        {
            try
            {
                // Generate random nonce (IV)
                byte[] iv = new byte[NonceSize];
                new SecureRandom().NextBytes(iv);

                // Convert plaintext to bytes
                byte[] plaintextBytes = Encoding.UTF8.GetBytes(plaintext);

                // Create cipher
                GcmBlockCipher cipher = new(new AesEngine());

                AeadParameters parameters = new(
                    new KeyParameter(_encryptionKey),
                    MacSize * 8,
                    iv);

                cipher.Init(true, parameters);

                // Encrypt
                byte[] cipherText = new byte[cipher.GetOutputSize(plaintextBytes.Length)];
                int len = cipher.ProcessBytes(plaintextBytes, 0, plaintextBytes.Length, cipherText, 0);
                cipher.DoFinal(cipherText, len);

                // Extract the authentication tag (last MacSize bytes)
                byte[] tag = new byte[MacSize];
                Array.Copy(cipherText, cipherText.Length - MacSize, tag, 0, MacSize);

                // The actual ciphertext is everything except the tag
                byte[] encryptedData = new byte[cipherText.Length - MacSize];
                Array.Copy(cipherText, 0, encryptedData, 0, encryptedData.Length);

                // Create and return the payload structure
                return new EncryptedPayload
                {
                    val = Convert.ToBase64String(encryptedData),
                    vec = Convert.ToBase64String(iv),
                    tag = Convert.ToBase64String(tag),
                };
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Encryption failed: {ex.Message}", ex, LogTag.Network);
                return null;
            }
        }

        private string DecryptFromPayload(EncryptedPayload encryptedPayload)
        {
            try
            {
                // Get components from payload
                byte[] encryptedData = Convert.FromBase64String(encryptedPayload.val);
                byte[] iv = Convert.FromBase64String(encryptedPayload.vec);
                byte[] tag = Convert.FromBase64String(encryptedPayload.tag);

                // Combine ciphertext and tag (GCM expects them together)
                byte[] cipherText = new byte[encryptedData.Length + tag.Length];
                Array.Copy(encryptedData, 0, cipherText, 0, encryptedData.Length);
                Array.Copy(tag, 0, cipherText, encryptedData.Length, tag.Length);

                // Create cipher
                GcmBlockCipher cipher = new(new AesEngine());

                AeadParameters parameters = new(
                    new KeyParameter(_encryptionKey),
                    MacSize * 8,
                    iv);

                cipher.Init(false, parameters);

                // Decrypt
                byte[] plaintextBytes = new byte[cipher.GetOutputSize(cipherText.Length)];
                int len = cipher.ProcessBytes(cipherText, 0, cipherText.Length, plaintextBytes, 0);
                cipher.DoFinal(plaintextBytes, len);

                return Encoding.UTF8.GetString(plaintextBytes).TrimEnd('\0');
            }
            catch (Exception ex)
            {
                TyrLog.Exception($"Decryption failed: {ex.Message}", ex, LogTag.Network);
                return null;
            }
        }
    }
}
