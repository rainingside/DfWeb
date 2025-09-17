using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.Hash;

public abstract class HashHelper
{
    public virtual HashAlgorithm GetHashAlgorithm()
    {
        throw new NotImplementedException();
    }

    public virtual string Hash(string plainText)
    {
        using (var hash = GetHashAlgorithm())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] hashBytes = hash.ComputeHash(inputBytes);
            return Convert.ToBase64String(hashBytes);
        }
    }

    public virtual string Hash(byte[] bytes)
    {
        using (var hash = GetHashAlgorithm())
        {
            byte[] hashBytes = hash.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes);
        }
    }

    public virtual bool VerifySignature(string plainText, string signature)
    {
        using (var hash = GetHashAlgorithm())
        {
            byte[] inputBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] hashBytes = hash.ComputeHash(inputBytes);
            return Convert.ToBase64String(hashBytes) == signature;
        }
    }

    public virtual bool VerifySignature(byte[] bytes, string signature)
    {
        using (var hash = GetHashAlgorithm())
        {
            byte[] hashBytes = hash.ComputeHash(bytes);
            return Convert.ToBase64String(hashBytes) == signature;
        }
    }
}
