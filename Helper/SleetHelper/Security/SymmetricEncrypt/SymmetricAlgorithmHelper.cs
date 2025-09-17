using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.SymmetricEncrypt;

public abstract class SymmetricAlgorithmHelper
{
    protected readonly int _saltLength;

    public SymmetricAlgorithmHelper(int saltLength = 8)
    {
        _saltLength = saltLength;
    }

    public virtual SymmetricAlgorithm GetSymmetricAlgorithm() 
    {
        throw new NotImplementedException();
    }

    public virtual string Encrypt(string plainText, string password)
    {
        using (var alg = GetSymmetricAlgorithm())
        {
            var salt = GenerateRandomSalt();
            InitKeyIV(alg, salt, password);
            var encryptor = alg.CreateEncryptor(alg.Key, alg.IV);
            using (var msEncrypt = new MemoryStream())
            {
                // 将盐值写入流
                msEncrypt.Write(salt, 0, salt.Length);
                using (CryptoStream csEncrypt = new CryptoStream(msEncrypt, encryptor, CryptoStreamMode.Write))
                {
                    using (StreamWriter swEncrypt = new StreamWriter(csEncrypt))
                    {
                        // 将明文写入加密流
                        swEncrypt.Write(plainText);
                    }
                }
                // 返回加密后的字节数组并转换为Base64字符串
                return Convert.ToBase64String(msEncrypt.ToArray());
            }
        }
    }

    public virtual string Decrypt(string cipherText, string password)
    {
        byte[] cipherBytes = Convert.FromBase64String(cipherText);

        using (var alg = GetSymmetricAlgorithm())
        {
            // 提取盐值（存储在密文的前面部分）
            byte[] salt = new byte[_saltLength]; // 假设盐值是16字节
            Array.Copy(cipherBytes, 0, salt, 0, salt.Length);

            // 使用提取的盐值生成密钥和 IV
            InitKeyIV(alg, salt, password);

            // 创建解密器
            ICryptoTransform decryptor = alg.CreateDecryptor(alg.Key, alg.IV);

            using (MemoryStream msDecrypt = new MemoryStream(cipherBytes, salt.Length, cipherBytes.Length - salt.Length))
            {
                using (CryptoStream csDecrypt = new CryptoStream(msDecrypt, decryptor, CryptoStreamMode.Read))
                {
                    using (StreamReader srDecrypt = new StreamReader(csDecrypt))
                    {
                        // 读取解密后的明文
                        return srDecrypt.ReadToEnd();
                    }
                }
            }
        }
    }

    /// <summary>
    /// 生成随机盐值
    /// </summary>
    /// <returns></returns>
    protected byte[] GenerateRandomSalt()
    {
        using (var rng = RandomNumberGenerator.Create())
        {
            byte[] salt = new byte[_saltLength];
            rng.GetBytes(salt);
            return salt;
        }
    }
    protected void InitKeyIV(SymmetricAlgorithm alg, byte[] salt, string password)
    {
        // 使用 PBKDF2 生成密钥和 IV
        byte[] key = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 1000, alg.KeySize / 8);
        byte[] iv = KeyDerivation.Pbkdf2(password, salt, KeyDerivationPrf.HMACSHA256, 1000, alg.BlockSize / 8);
        alg.Key = key;
        alg.IV = iv;
    }
}
