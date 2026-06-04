using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace Shared.Encryption
{
    public interface ICryptoService
    {
        string Encrypt(string plainText);
        string Decrypt(string cipherText);
    }

    public class AesCryptoService : ICryptoService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public AesCryptoService(string key, string iv)
        {
            _key = Encoding.UTF8.GetBytes(key);
            _iv  = Encoding.UTF8.GetBytes(iv);
        }

        public string Encrypt(string plainText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV  = _iv;

            using var ms        = new MemoryStream();
            using var encryptor = aes.CreateEncryptor();
            using var cs        = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);
            using (var sw       = new StreamWriter(cs))
                sw.Write(plainText);

            return Convert.ToBase64String(ms.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            using var aes = Aes.Create();
            aes.Key = _key;
            aes.IV  = _iv;

            var buffer = Convert.FromBase64String(cipherText);
            using var ms        = new MemoryStream(buffer);
            using var decryptor = aes.CreateDecryptor();
            using var cs        = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);
            using var sr        = new StreamReader(cs);
            return sr.ReadToEnd();
        }
    }
}
