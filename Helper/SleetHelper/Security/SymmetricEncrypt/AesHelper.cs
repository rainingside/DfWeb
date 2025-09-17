using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SleetHelper.Security.SymmetricEncrypt;

public class AesHelper : SymmetricAlgorithmHelper
{
    public override SymmetricAlgorithm GetSymmetricAlgorithm()
    {
        return Aes.Create();
    }
}
