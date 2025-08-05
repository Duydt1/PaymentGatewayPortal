using System.Security.Cryptography;
using System.Text;

namespace PaymentGatewayPortal.Commons
{
	public static class EncryptData
    {
        private const int iterationCount = 1989;
        private const int keySize = 256;
        private const int IV_SIZE = 128;
        private const string mySecretKey = "Runsystem!@#2020";

        private static readonly Encoding _encoding = Encoding.UTF8;

        public static string Encrypt(string strToEncrypt)
        {
            try
            {
                if (string.IsNullOrEmpty(strToEncrypt))
                {
                    return null;
                }
                string salt = ToHex(GenerateRandom(keySize / 8));
                Console.WriteLine(salt);
                string iv = ToHex(GenerateRandom(IV_SIZE / 8));
                Console.WriteLine(iv);
                byte[] secretKey = MySecretKey(salt, mySecretKey);
                string cipherText = Encrypt(salt, iv, secretKey, strToEncrypt);
                return salt + iv + cipherText;
            }
            catch (Exception e)
            {
                Console.WriteLine("Encrypt has Exceptions: " + e.Message);
                return null;
            }
        }

        private static string Encrypt(string salt, string iv, byte[] passPhrase, string
    plainText)
        {
            try
            {
                using Aes aesAlg = Aes.Create();
                aesAlg.Key = passPhrase;
                aesAlg.IV = ToByteArray(iv);
                aesAlg.Mode = CipherMode.CBC;
                aesAlg.Padding = PaddingMode.PKCS7;

                ICryptoTransform encryptor = aesAlg.CreateEncryptor(aesAlg.Key,
    aesAlg.IV);
                byte[] cipherText =
    encryptor.TransformFinalBlock(_encoding.GetBytes(plainText), 0,
    plainText.Length);

                string cipherTextString;
                cipherTextString = ToBase64(cipherText);
                return cipherTextString;
            }
            catch (Exception e)
            {
                Console.WriteLine("Encrypt has Exceptions: " + e.Message);
                return null;
            }
        }

        private static byte[] MySecretKey(string salt, string key)
        {
            byte[] saltBytes = ToByteArray(salt);
            Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(key, saltBytes,
    iterationCount);
            byte[] rs = pbkdf2.GetBytes(keySize / 8);
            return rs;
        }

        private static byte[] GenerateRandom(int length)
        {
            using RNGCryptoServiceProvider rng = new
    RNGCryptoServiceProvider();
            byte[] randomBytes = new byte[length];
            rng.GetBytes(randomBytes);
            return randomBytes;
        }

        private static byte[] ToByteArray(string hexString)
        {
            int hexStringLength = hexString.Length;
            byte[] bytes = new byte[hexStringLength / 2];
            for (int i = 0; i < hexStringLength; i += 2)
            {
                bytes[i / 2] = Convert.ToByte(hexString.Substring(i, 2), 16);
            }
            return bytes;
        }

        private static string ToHex(byte[] ba)
        {
            return BitConverter.ToString(ba).Replace("-", "");
        }

        private static string ToBase64(byte[] ba)
        {
            return Convert.ToBase64String(ba);
        }
    }
}
